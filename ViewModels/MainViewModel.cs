using System;
using System.IO;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 主窗体 ViewModel：负责工程级命令（新建/打开/导入/保存/另存为）与全局状态文本。
    /// 所有文件对话框通过 IDialogService 完成，保持视图与逻辑解耦。
    /// </summary>
    public class MainViewModel : ObservableObject
    {
        private readonly IProjectService _projectService;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private string _statusText = "就绪";

        public MainViewModel()
        {
            _projectService = AppServices.ProjectService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            NewProjectCommand = new RelayCommand(NewProject);
            OpenProjectCommand = new RelayCommand(OpenProject);
            ImportProjectCommand = new RelayCommand(ImportProject);
            SaveProjectCommand = new RelayCommand(SaveProject);
            SaveAsProjectCommand = new RelayCommand(SaveAsProject);
            ExitCommand = new RelayCommand(() => RaiseExitRequested());
            AboutCommand = new RelayCommand(ShowAbout);

            _session.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "CurrentProject" || e.PropertyName == "CurrentProjectPath" ||
                    e.PropertyName == "ProjectDisplayName" || e.PropertyName == "IsDirty")
                {
                    OnPropertyChanged("WindowTitle");
                    OnPropertyChanged("ProjectSummary");
                    OnPropertyChanged("DirtyText");
                }
            };

            // 启动即用：软件打开时若没有工程，直接给一份空白工程，不必再点“新建工程”
            EnsureStartupBlankProject();
        }

        /// <summary>
        /// 启动时保证有可编辑工程：没有工程时自动创建空白工程（只在内存中，点“保存工程”时才落盘）。
        /// 空白工程不带演示流程与预置 ROI，用户从左侧工具箱拖工具开始搭建。
        /// </summary>
        private void EnsureStartupBlankProject()
        {
            if (_session.HasProject)
            {
                return;
            }

            try
            {
                VisionProject project = _projectService.CreateNew(null, null);
                project.Name = "空白工程_" + DateTime.Now.ToString("yyyyMMdd_HHmm");
                project.Remark = "空白工程：从左侧视觉工具箱拖入工具并连线，保存后即成为 *.vprj 工程文件。";
                project.Rois.Clear();

                // 关键：显式给一个空流程，避免走“Flow == null → CreateDefault()”生成演示链
                project.Flow = new VisionFlow();

                _session.SetProject(project, null);
                _session.IsDirty = true; // 未保存 → 关闭程序时会提示保存
                StatusText = "已自动创建空白工程：从左侧视觉工具箱拖入工具开始搭建，保存工程后即成为 *.vprj 文件";
                _log.Info("启动自动创建空白工程：" + project.Name);
            }
            catch (Exception ex)
            {
                _log.Error("启动自动创建空白工程失败", ex);
                StatusText = "自动创建空白工程失败：" + ex.Message;
            }
        }

        /// <summary>请求关闭主窗体。</summary>
        public event EventHandler ExitRequested;

        public ICommand NewProjectCommand { get; private set; }

        public ICommand OpenProjectCommand { get; private set; }

        public ICommand ImportProjectCommand { get; private set; }

        public ICommand SaveProjectCommand { get; private set; }

        public ICommand SaveAsProjectCommand { get; private set; }

        public ICommand ExitCommand { get; private set; }

        public ICommand AboutCommand { get; private set; }

        public VisionSession Session
        {
            get { return _session; }
        }

        public string WindowTitle
        {
            get { return "工业机器视觉分析图表软件 Demo V1.0  -  " + _session.ProjectDisplayName; }
        }

        public string ProjectSummary
        {
            get
            {
                VisionProject project = _session.CurrentProject;
                if (project == null)
                {
                    return "未打开工程：请先在“工程管理 → 工程列表”中新建或打开工程";
                }

                return string.Format("工程：{0} | 编码：{1} | ROI：{2} 个 | 算法：阈值 {3} / Canny {4}-{5}",
                    project.Name, project.Code, project.Rois == null ? 0 : project.Rois.Count,
                    project.Parameter == null ? 0 : project.Parameter.Threshold,
                    project.Parameter == null ? 0 : project.Parameter.EdgeLow,
                    project.Parameter == null ? 0 : project.Parameter.EdgeHigh);
            }
        }

        public string DirtyText
        {
            get { return _session.IsDirty ? "未保存" : string.Empty; }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public string ProjectPathText
        {
            get { return string.IsNullOrWhiteSpace(_session.CurrentProjectPath) ? "（未保存）" : _session.CurrentProjectPath; }
        }

        #region 工程命令

        private void NewProject()
        {
            try
            {
                VisionProject project = _projectService.CreateNew(null, null);

                // 新建 = 空白：不预置 ROI、不预置演示流程
                project.Rois.Clear();
                project.Flow = new VisionFlow();

                _session.SetProject(project, null);
                _session.IsDirty = true;
                _log.Info("新建工程：" + project.Name);
                StatusText = "已新建空白工程，请在“工程属性”页填写信息后保存";
                AppServices.Navigation.Navigate(PageKeys.ProjectProperty);
            }
            catch (Exception ex)
            {
                _log.Error("新建工程失败", ex);
                _dialog.ShowError("新建工程失败：" + ex.Message);
            }
        }

        private void OpenProject()
        {
            string path = _dialog.OpenFile("打开视觉工程", AppPaths.ProjectFilter, AppPaths.DefaultProjectDirectory);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            LoadProject(path, "打开");
        }

        private void ImportProject()
        {
            string path = _dialog.OpenFile("导入视觉工程文件（*.vprj）", AppPaths.ProjectFilter, AppPaths.DefaultProjectDirectory);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            // 导入：读取外部工程后另存一份到本机工程目录，避免直接改写来源文件
            try
            {
                VisionProject imported = _projectService.Load(path);
                string target = _projectService.GetDefaultProjectPath(imported);
                if (File.Exists(target) && !string.Equals(target, path, StringComparison.OrdinalIgnoreCase))
                {
                    target = Path.Combine(Path.GetDirectoryName(target),
                        Path.GetFileNameWithoutExtension(target) + "_导入" + DateTime.Now.ToString("HHmmss") + AppPaths.ProjectExtension);
                }

                imported.Id = Guid.NewGuid().ToString("N");
                _projectService.Save(imported, target);
                _session.SetProject(imported, target);
                _log.Info(string.Format("导入工程：{0} -> {1}", path, target));
                StatusText = "工程已导入并保存到：" + target;
                OnPropertyChanged("ProjectPathText", "WindowTitle", "ProjectSummary");
                AppServices.Navigation.Navigate(PageKeys.ProjectList);
            }
            catch (Exception ex)
            {
                _log.Error("导入工程失败：" + path, ex);
                _dialog.ShowError("导入工程失败：" + ex.Message);
            }
        }

        private void LoadProject(string path, string action)
        {
            try
            {
                VisionProject project = _projectService.Load(path);
                _session.SetProject(project, path);
                _projectService.MarkRecent(path);
                _log.Info(string.Format("{0}工程：{1}", action, path));
                StatusText = string.Format("{0}工程成功：{1}", action, project.Name);
                OnPropertyChanged("ProjectPathText", "WindowTitle", "ProjectSummary");
                AppServices.Navigation.Navigate(PageKeys.ImageAnalysis);
            }
            catch (Exception ex)
            {
                _log.Error(action + "工程失败：" + path, ex);
                _dialog.ShowError(action + "工程失败：" + ex.Message);
            }
        }

        private void SaveProject()
        {
            if (_session.CurrentProject == null)
            {
                _dialog.ShowWarning("当前没有打开的工程，请先新建或打开工程。");
                return;
            }

            string path = _session.CurrentProjectPath;
            if (string.IsNullOrWhiteSpace(path))
            {
                path = _dialog.SaveFile("保存视觉工程", AppPaths.ProjectFilter,
                    _projectService.GetDefaultProjectPath(_session.CurrentProject), AppPaths.DefaultProjectDirectory);
                if (string.IsNullOrWhiteSpace(path))
                {
                    return;
                }
            }

            SaveTo(path);
        }

        private void SaveAsProject()
        {
            if (_session.CurrentProject == null)
            {
                _dialog.ShowWarning("当前没有打开的工程，请先新建或打开工程。");
                return;
            }

            string path = _dialog.SaveFile("工程另存为", AppPaths.ProjectFilter,
                _projectService.GetDefaultProjectPath(_session.CurrentProject), AppPaths.DefaultProjectDirectory);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            SaveTo(path);
        }

        private void SaveTo(string path)
        {
            try
            {
                _projectService.Save(_session.CurrentProject, path);
                _session.MarkSaved(AppendExtension(path));
                _log.Info("保存工程：" + path);
                StatusText = "工程已保存：" + path;
                OnPropertyChanged("ProjectPathText", "WindowTitle", "ProjectSummary", "DirtyText");
            }
            catch (Exception ex)
            {
                _log.Error("保存工程失败：" + path, ex);
                _dialog.ShowError("保存工程失败：" + ex.Message);
            }
        }

        private static string AppendExtension(string path)
        {
            return string.Equals(Path.GetExtension(path), AppPaths.ProjectExtension, StringComparison.OrdinalIgnoreCase)
                ? path
                : path + AppPaths.ProjectExtension;
        }

        #endregion

        private void ShowAbout()
        {
            _dialog.ShowInfo(
                "工业机器视觉分析图表软件 Demo V1.0\r\n\r\n" +
                "技术栈：C# / .NET Framework 4.7.2 / WinForms / OpenCvSharp4\r\n" +
                "架构：三层架构（Views - BLL - DAL）+ MVVM，多级页面导航\r\n" +
                "功能：工程管理（新建/打开/导入/保存工程）、图像处理与尺寸测量、" +
                "可视化流程编排（计数 / 缺陷 / 尺寸 / 定位 / 识别，拖拽节点连线并随工程保存）、" +
                "直方图与投影曲线分析、检测记录持久化与导出。");
        }

        private void RaiseExitRequested()
        {
            EventHandler handler = ExitRequested;
            if (handler != null)
            {
                handler(this, EventArgs.Empty);
            }
        }
    }
}
