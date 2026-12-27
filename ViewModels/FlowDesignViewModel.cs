using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>流程执行结果的一行（供页面列表 / 状态区展示）。</summary>
    public class FlowStepItem
    {
        public string NodeId { get; set; }

        public int Index { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public string ElapsedText { get; set; }

        public string StateText { get; set; }
    }

    /// <summary>
    /// “视觉工作台” ViewModel：维护流程模型（节点 + 参数 + 连线）、执行整条流程、
    /// 保存流程到工程，并管理画布选中节点的结果图（供右侧图像区显示）。
    /// 算法全部在 BLL.VisionFlowService 内完成，View 只做交互。
    /// </summary>
    public class FlowDesignViewModel : ObservableObject
    {
        private readonly IVisionFlowService _flowService;
        private readonly IProjectService _projectService;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private readonly Dictionary<string, Bitmap> _stepImages = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);
        private readonly Dictionary<string, Bitmap> _nodeImages = new Dictionary<string, Bitmap>(StringComparer.OrdinalIgnoreCase);
        private VisionFlow _flow;
        private Bitmap _previewImage;
        private Bitmap _sourceImage;
        private Bitmap _finalImage;
        private Bitmap _sourcePreviewState;
        private FlowNode _selectedNode;
        private string _statusText = "从左侧“视觉工具”把节点拖到中间画布，拖动节点右侧圆点连线，然后点击“执行流程”。";
        private bool _isBusy;

        public FlowDesignViewModel()
        {
            _flowService = AppServices.FlowService;
            _projectService = AppServices.ProjectService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            Steps = new BindingList<FlowStepItem>();

            ExecuteCommand = new RelayCommand(Execute);
            SaveCommand = new RelayCommand(SaveProject);
            ResetDemoCommand = new RelayCommand(ResetDemoFlow);
            ClearCommand = new RelayCommand(ClearFlow);

            _session.ProjectChanged += (s, e) => SyncFromProject();
            SyncFromProject();
        }

        public BindingList<FlowStepItem> Steps { get; private set; }

        public ICommand ExecuteCommand { get; private set; }

        public ICommand SaveCommand { get; private set; }

        public ICommand ResetDemoCommand { get; private set; }

        public ICommand ClearCommand { get; private set; }

        public VisionFlow Flow
        {
            get { return _flow; }
            private set
            {
                if (SetProperty(ref _flow, value))
                {
                    OnPropertyChanged("FlowSummary");
                    OnPropertyChanged("HasFlow");
                }
            }
        }

        public bool HasFlow
        {
            get { return _flow != null && _flow.Nodes.Count > 0; }
        }

        public string FlowSummary
        {
            get
            {
                if (_flow == null)
                {
                    return "未加载流程";
                }

                return string.Format("节点 {0} 个 · 连线 {1} 条", _flow.Nodes.Count, _flow.Links.Count);
            }
        }

        /// <summary>右侧图像区当前显示的位图（结果图 / 节点结果 / 原图）。生命周期由本 VM 管理。</summary>
        public Bitmap PreviewImage
        {
            get { return _previewImage; }
            private set { SetProperty(ref _previewImage, value); }
        }

        /// <summary>
        /// 流程输入的原图：图像源节点选了自定义图像时优先用它，否则用工程图像。
        /// 供右侧“原图”页签显示；返回的位图由本 VM 持有，显示方只读不释放。
        /// </summary>
        public Bitmap SourcePreviewImage
        {
            get
            {
                if (_flow != null)
                {
                    FlowNode source = _flow.Nodes.Find(n => n.Type == FlowNodeType.ImageSource);
                    if (source != null && !string.IsNullOrWhiteSpace(source.ImagePath))
                    {
                        Bitmap custom = LoadNodeImage(source.ImagePath);
                        if (custom != null)
                        {
                            return custom;
                        }
                    }
                }

                return _sourceImage;
            }
        }

        public FlowNode SelectedNode
        {
            get { return _selectedNode; }
        }

        public bool HasSelection
        {
            get { return _selectedNode != null; }
        }

        public string SelectedTitle
        {
            get
            {
                if (_selectedNode == null)
                {
                    return "未选择工具";
                }

                string code = FlowCatalog.GetShortCode(_selectedNode.Type);
                return string.Format("{0}  [{1}]", _selectedNode.Title, code);
            }
        }

        public string SelectedHint
        {
            get
            {
                if (_selectedNode == null)
                {
                    return "点击画布上的工具节点，可在此调整参数并查看该节点的结果图。";
                }

                return FlowCatalog.GetDescription(_selectedNode.Type);
            }
        }

        public string SelectedStateText
        {
            get
            {
                if (_selectedNode == null)
                {
                    return "—";
                }

                switch (_selectedNode.RunState)
                {
                    case NodeRunState.Success:
                        return string.Format("运行成功 · {0} ms", _selectedNode.ElapsedMs);
                    case NodeRunState.Failed:
                        return "运行失败";
                    default:
                        return "待运行";
                }
            }
        }

        public string SelectedResultText
        {
            get
            {
                if (_selectedNode == null)
                {
                    return string.Empty;
                }

                if (string.IsNullOrWhiteSpace(_selectedNode.RunMessage))
                {
                    return "尚未执行：设置好参数后点击上方“执行流程”。";
                }

                return _selectedNode.RunMessage;
            }
        }

        /// <summary>节点在流程中的上游 / 下游（供属性面板显示参数流向）。</summary>
        public string SelectedFlowNeighbors
        {
            get
            {
                if (_selectedNode == null || _flow == null)
                {
                    return string.Empty;
                }

                FlowNode up = null;
                FlowNode down = null;
                foreach (FlowLink link in _flow.Links)
                {
                    if (link.ToId == _selectedNode.Id)
                    {
                        up = _flow.Find(link.FromId);
                    }

                    if (link.FromId == _selectedNode.Id)
                    {
                        down = _flow.Find(link.ToId);
                    }
                }

                return string.Format("上游：{0}    下游：{1}",
                    up == null ? "（无，流程起点）" : up.Title,
                    down == null ? "（无，流程终点）" : down.Title);
            }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public bool IsBusy
        {
            get { return _isBusy; }
            set { SetProperty(ref _isBusy, value); }
        }

        #region 选择与参数

        /// <summary>画布选中节点变化：刷新属性面板与右侧结果图。</summary>
        public void SelectNode(FlowNode node)
        {
            _selectedNode = node;
            RefreshPreview();
            OnPropertyChanged("SelectedTitle", "SelectedHint", "SelectedStateText", "SelectedResultText",
                "SelectedFlowNeighbors", "SelectedSourceImageText");
            if (node != null)
            {
                StatusText = string.Format("已选中“{0}”：{1}", node.Title, SelectedStateText);
            }
        }

        /// <summary>修改数值参数（属性面板 NumericUpDown 调用），并让该节点回到“待运行”状态。</summary>
        public void SetNodeNumber(FlowNode node, string key, double value)
        {
            if (node == null)
            {
                return;
            }

            node.SetNumber(key, value);
            AfterNodeEdited(node);
        }

        /// <summary>修改开关参数（属性面板 CheckBox 调用）。</summary>
        public void SetNodeBool(FlowNode node, string key, bool value)
        {
            if (node == null)
            {
                return;
            }

            node.SetBool(key, value);
            AfterNodeEdited(node);
        }

        /// <summary>
        /// 图像源节点“选择图像”：<paramref name="path"/> 为空表示撤消，回到工程配置的图像。
        /// 图像随工程保存（FlowNode.ImagePath），执行时优先使用。
        /// </summary>
        public void SetSourceImage(FlowNode node, string path)
        {
            if (node == null || node.Type != FlowNodeType.ImageSource)
            {
                return;
            }

            node.ImagePath = string.IsNullOrWhiteSpace(path) ? null : path;
            node.RunState = NodeRunState.None;
            AfterNodeEdited(node);
            OnPropertyChanged("SelectedSourceImageText");

            StatusText = string.IsNullOrWhiteSpace(node.ImagePath)
                ? "图像源已恢复使用工程图像，点击“执行流程”生效。"
                : "图像源已选择：" + Path.GetFileName(node.ImagePath) + "，点击“执行流程”生效。";
        }

        /// <summary>图像源节点当前使用的图像（供属性面板显示）。</summary>
        public string SelectedSourceImageText
        {
            get
            {
                if (_selectedNode == null || _selectedNode.Type != FlowNodeType.ImageSource)
                {
                    return string.Empty;
                }

                VisionProject project = _session.CurrentProject;
                if (!string.IsNullOrWhiteSpace(_selectedNode.ImagePath))
                {
                    return "当前图像：" + Path.GetFileName(_selectedNode.ImagePath) +
                        (File.Exists(_selectedNode.ImagePath) ? string.Empty : "（文件不存在，执行时回落到工程图像）");
                }

                string projectImage = project == null ? null : project.ImagePath;
                return string.IsNullOrWhiteSpace(projectImage)
                    ? "当前图像：未设置（请选择一张图像）"
                    : "当前图像：工程图像 " + Path.GetFileName(projectImage);
            }
        }

        private void AfterNodeEdited(FlowNode node)
        {
            Bitmap old;
            if (_stepImages.TryGetValue(node.Id, out old))
            {
                _stepImages.Remove(node.Id);
                old.Dispose();
            }

            MarkDirty();
            OnPropertyChanged("SelectedStateText", "SelectedResultText");
            if (ReferenceEquals(node, _selectedNode))
            {
                RefreshPreview();
            }
        }

        private void MarkDirty()
        {
            if (_session.CurrentProject != null)
            {
                _session.CurrentProject.Flow = _flow;
                _session.IsDirty = true;
            }
        }

        /// <summary>画布修改流程后调用：标记工程未保存并刷新摘要。</summary>
        public void NotifyFlowChanged()
        {
            MarkDirty();
            OnPropertyChanged("FlowSummary", "HasFlow", "SelectedFlowNeighbors");
        }

        /// <summary>流程结构变化（增删节点 / 连线）后清空旧结果图，避免显示与流程不一致。</summary>
        public void InvalidateResults()
        {
            DisposeRunImages();
            Steps.Clear();
            if (_flow != null)
            {
                _flow.ResetRunState();
            }

            OnPropertyChanged("SelectedStateText", "SelectedResultText");
            RefreshPreview();
        }

        #endregion

        #region 工程同步

        private void SyncFromProject()
        {
            ClearAllImages();
            Steps.Clear();

            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                Flow = new VisionFlow();
                _selectedNode = null;
                StatusText = "当前没有打开的工程：请用顶部“加载工程”打开，或点“工程列表”新建。";
                OnPropertyChanged("HasSelection", "SelectedTitle", "SelectedHint");
                return;
            }

            if (project.Flow == null)
            {
                project.Flow = VisionFlow.CreateDefault();
            }

            // 旧工程可能是横向摆放：载入时统一成“从上到下”，不必手工点“纵向排列”
            project.Flow.NormalizeVerticalLayout();

            Flow = project.Flow;
            _selectedNode = null;
            LoadSourceImage(project.ImagePath);
            RefreshPreview();
            StatusText = Flow.Nodes.Count == 0
                ? string.Format("空白工程“{0}”已就绪：从左侧视觉工具箱拖入工具开始搭建，保存后生成 *.vprj 工程文件。", project.Name)
                : string.Format("已载入工程“{0}”：{1}。在左侧选择工具可调参数，修改后点“保存工程”。",
                    project.Name, FlowSummary);
            OnPropertyChanged("HasSelection", "SelectedTitle", "SelectedHint", "SelectedStateText", "SelectedResultText");
        }

        private void LoadSourceImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
            {
                return;
            }

            try
            {
                // 用流复制一份，避免占用图像文件句柄
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Bitmap temp = new Bitmap(stream))
                {
                    _sourceImage = new Bitmap(temp);
                }
            }
            catch (Exception ex)
            {
                _log.Error("载入原图失败：" + path, ex);
            }
        }

        private void ClearAllImages()
        {
            DisposeRunImages();
            PreviewImage = null;
            _sourcePreviewState = null;
            if (_sourceImage != null)
            {
                _sourceImage.Dispose();
                _sourceImage = null;
            }

            foreach (Bitmap image in _nodeImages.Values)
            {
                image.Dispose();
            }

            _nodeImages.Clear();
        }

        private void DisposeRunImages()
        {
            foreach (Bitmap image in _stepImages.Values)
            {
                image.Dispose();
            }

            _stepImages.Clear();
            if (_finalImage != null)
            {
                _finalImage.Dispose();
                _finalImage = null;
            }
        }

        /// <summary>按“选中节点结果 → 图像源自选图像 → 流程最终图 → 工程原图”的顺序选择右侧显示图。</summary>
        private void RefreshPreview()
        {
            Bitmap next = null;
            if (_selectedNode != null)
            {
                _stepImages.TryGetValue(_selectedNode.Id, out next);
                if (next == null && _selectedNode.Type == FlowNodeType.ImageSource)
                {
                    next = LoadNodeImage(_selectedNode.ImagePath);
                }
            }

            if (next == null)
            {
                next = _finalImage ?? _sourceImage;
            }

            PreviewImage = next;

            // 原图页签只在“输入图真的换了”时刷新，避免每次点选节点都复制一张图
            Bitmap sourceNow = SourcePreviewImage;
            if (!ReferenceEquals(sourceNow, _sourcePreviewState))
            {
                _sourcePreviewState = sourceNow;
                OnPropertyChanged("SourcePreviewImage");
            }
        }

        /// <summary>按路径缓存图像源节点自选图像（生命周期由本 VM 统一释放）。</summary>
        private Bitmap LoadNodeImage(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                return null;
            }

            Bitmap cached;
            if (_nodeImages.TryGetValue(path, out cached))
            {
                return cached;
            }

            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                using (FileStream stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
                using (Bitmap temp = new Bitmap(stream))
                {
                    cached = new Bitmap(temp);
                }

                _nodeImages[path] = cached;
                return cached;
            }
            catch (Exception ex)
            {
                _log.Error("载入图像源图像失败：" + path, ex);
                return null;
            }
        }

        #endregion

        #region 执行与保存

        /// <summary>执行范围：整个工程 / 选中那条流程（起点到选中节点）/ 只运行选中的工具。</summary>
        public enum FlowRunScope
        {
            WholeProject = 0,
            SelectedChain = 1,
            SelectedTool = 2
        }

        private void Execute()
        {
            RunFlow(FlowRunScope.WholeProject);
        }

        /// <summary>运行整个工程：从头到尾执行当前工程的全部启用节点。</summary>
        public void RunWholeProject()
        {
            RunFlow(FlowRunScope.WholeProject);
        }

        /// <summary>运行单个流程：只执行“起点 → 当前选中节点”这条链路，下游节点保持不变。</summary>
        public void RunSelectedChain()
        {
            RunFlow(FlowRunScope.SelectedChain);
        }

        /// <summary>运行选中工具：只执行当前选中的这一个工具节点，输入图取自工程图像或图像源节点图像。</summary>
        public void RunSelectedTool()
        {
            RunFlow(FlowRunScope.SelectedTool);
        }

        private void RunFlow(FlowRunScope scope)
        {
            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                _dialog.ShowWarning("请先打开一个工程，再执行流程。");
                return;
            }

            if (scope != FlowRunScope.WholeProject)
            {
                if (_selectedNode == null)
                {
                    _dialog.ShowWarning(scope == FlowRunScope.SelectedChain
                        ? "请先在画布上选中一个工具节点，再运行到该节点的流程。"
                        : "请先在画布上选中一个工具节点，再运行该工具。");
                    return;
                }
            }

            string invalid = null;
            if (scope == FlowRunScope.WholeProject && (_flow == null || !_flow.Validate(out invalid)))
            {
                _dialog.ShowWarning(_flow == null ? "流程为空。" : invalid);
                return;
            }

            // 图像源节点可单独选择图像；未选择时回落到工程图像
            string effectiveImage = VisionFlowService.ResolveFlowImagePath(_flow, project.ImagePath);
            if (string.IsNullOrWhiteSpace(effectiveImage) || !File.Exists(effectiveImage))
            {
                _dialog.ShowWarning("流程没有可用的检测图像：请在“图像源”工具里选择图像，或在“工程属性”页配置工程图像。");
                return;
            }

            try
            {
                IsBusy = true;
                StatusText = scope == FlowRunScope.WholeProject
                    ? "正在运行整个工程……"
                    : scope == FlowRunScope.SelectedChain
                        ? "正在运行到选中节点的流程……"
                        : "正在运行选中工具……";

                FlowRunResult result = scope == FlowRunScope.WholeProject
                    ? _flowService.Run(effectiveImage, _flow, project.Parameter, project.GetActiveRoi())
                    : _flowService.RunSegment(effectiveImage, _flow, project.Parameter, project.GetActiveRoi(),
                        _selectedNode.Id, scope == FlowRunScope.SelectedTool);

                ApplyRunResult(result, scope);
            }
            catch (Exception ex)
            {
                _log.Error("执行视觉流程失败", ex);
                StatusText = "执行失败：" + ex.Message;
                _dialog.ShowError("执行流程失败：\r\n" + ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        /// <summary>把执行结果转成界面状态：每步结果图、节点绿/红状态、步骤列表、右侧预览。</summary>
        private void ApplyRunResult(FlowRunResult result, FlowRunScope scope)
        {
            DisposeRunImages();
            foreach (FlowStepResult step in result.Steps)
            {
                // 结果可能来自子流程的深拷贝节点：按 Id 回写到画布上的原节点
                FlowNode node = _flow == null ? null : _flow.Find(step.NodeId);
                if (node != null)
                {
                    node.RunState = step.Succeeded ? NodeRunState.Success : NodeRunState.Failed;
                    node.RunMessage = step.Message;
                    node.ElapsedMs = step.ElapsedMs;
                }

                if (step.Image != null && _flow != null && _flow.Find(step.NodeId) != null)
                {
                    _stepImages[step.NodeId] = step.Image;
                    step.Image = null;
                }
            }

            _finalImage = result.FinalImage;
            result.FinalImage = null;

            Steps.RaiseListChangedEvents = false;
            Steps.Clear();
            int index = 1;
            foreach (FlowStepResult step in result.Steps)
            {
                // 合成输入节点（只运行选中工具时补的）不出现在步骤列表里
                if (string.Equals(step.NodeId, VisionFlowService.SyntheticSourceId, StringComparison.Ordinal))
                {
                    continue;
                }

                Steps.Add(new FlowStepItem
                {
                    NodeId = step.NodeId,
                    Index = index++,
                    Title = step.Title,
                    Message = step.Message,
                    ElapsedText = step.ElapsedMs + " ms",
                    StateText = step.Succeeded ? "成功" : "失败"
                });
            }

            Steps.RaiseListChangedEvents = true;
            Steps.ResetBindings();

            string prefix = scope == FlowRunScope.WholeProject
                ? "整个工程"
                : scope == FlowRunScope.SelectedChain
                    ? "到选中节点的流程"
                    : "选中工具";
            StatusText = string.Format("已运行{0}：{1}", prefix, result.Message);
            _log.Info("流程执行（" + prefix + "）：" + result.Message);
            result.Dispose();

            OnPropertyChanged("SelectedStateText", "SelectedResultText", "SelectedFlowNeighbors");
            RefreshPreview();
        }

        private void SaveProject()
        {
            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                _dialog.ShowWarning("当前没有打开的工程，无法保存流程。");
                return;
            }

            // 画布上的修改必须先写回工程实体，再落盘
            project.Flow = _flow;

            string path = _session.CurrentProjectPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                path = _dialog.SaveFile("保存视觉工程", AppPaths.ProjectFilter,
                    _projectService.GetDefaultProjectPath(project), AppPaths.DefaultProjectDirectory);
                if (string.IsNullOrWhiteSpace(path))
                {
                    return;
                }
            }

            try
            {
                _projectService.Save(project, path);
                _session.MarkSaved(path);
                StatusText = string.Format("工程已保存（{0}）：{1}", FlowSummary, path);
                _log.Info("保存工程（含流程）：" + path);
                _dialog.ShowInfo("工程与流程图已保存：\r\n" + path);
            }
            catch (Exception ex)
            {
                _log.Error("保存工程失败", ex);
                _dialog.ShowError("保存工程失败：" + ex.Message);
            }
        }

        private void ResetDemoFlow()
        {
            VisionProject project = _session.CurrentProject;
            if (project == null)
            {
                _dialog.ShowWarning("请先打开一个工程，再加载示例流程。");
                return;
            }

            Flow = VisionFlow.CreateDefault();
            project.Flow = _flow;
            _session.IsDirty = true;
            DisposeRunImages();
            Steps.Clear();
            _selectedNode = null;
            OnPropertyChanged("Flow", "HasSelection", "SelectedTitle", "SelectedHint", "SelectedStateText", "SelectedResultText");
            RefreshPreview();
            StatusText = "已加载示例流程（图像源 → 计数 → 缺陷 → 尺寸 → 定位 → 识别），可直接执行或保存。";
        }

        private void ClearFlow()
        {
            VisionProject project = _session.CurrentProject;
            if (project == null || _flow == null || _flow.Nodes.Count == 0)
            {
                return;
            }

            if (!_dialog.Confirm("确定清空当前流程图吗？（不影响已保存的工程文件）"))
            {
                return;
            }

            Flow = new VisionFlow();
            project.Flow = _flow;
            _session.IsDirty = true;
            DisposeRunImages();
            Steps.Clear();
            _selectedNode = null;
            OnPropertyChanged("Flow", "HasSelection", "SelectedTitle", "SelectedHint", "SelectedStateText", "SelectedResultText");
            RefreshPreview();
            StatusText = "流程已清空，可从左侧工具箱重新拖入节点。";
        }

        #endregion
    }
}
