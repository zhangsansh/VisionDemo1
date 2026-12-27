using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 向导里一行参数（数值 / 开关），界面按 Kind 渲染不同编辑器。
    /// </summary>
    public sealed class WizardParameterItem
    {
        public WizardParameterItem(NodeParameterSpec spec, string text, bool flag)
        {
            Spec = spec;
            Text = text;
            Flag = flag;
        }

        public NodeParameterSpec Spec { get; private set; }

        public string Key
        {
            get { return Spec.Key; }
        }

        public string Label
        {
            get { return Spec.Label; }
        }

        public string Unit
        {
            get { return Spec.Unit; }
        }

        public NodeParameterKind Kind
        {
            get { return Spec.Kind; }
        }

        /// <summary>数值参数的文本值（解析失败时用默认值）。</summary>
        public string Text { get; set; }

        /// <summary>开关参数的当前值。</summary>
        public bool Flag { get; set; }

        public double NumberValue
        {
            get
            {
                double parsed;
                if (double.TryParse(Text, out parsed))
                {
                    return Math.Min(Spec.Max, Math.Max(Spec.Min, parsed));
                }

                return Spec.DefaultNumber;
            }
        }
    }

    /// <summary>
    /// 应用向导（对照 VisionPro 的 Application Wizard）：
    /// 图像源 → 工具与区域 → 参数 → 判定规则 → 输出与记录 → 完成，
    /// 每一步只问一件事，最后一次性生成一个可直接运行的工程 / Job。
    /// </summary>
    public class ApplicationWizardViewModel : ObservableObject
    {
        /// <summary>六个步骤的标题（界面左侧步骤条与“步骤 n/6”都用它）。</summary>
        public static readonly string[] StepTitles =
        {
            "图像源",
            "工具与检测区域",
            "工具参数",
            "判定规则",
            "输出与记录",
            "完成"
        };

        private readonly IProjectService _projectService;
        private readonly ILogService _log;

        private int _currentStep;
        private string _statusText = "第 1 步：先选一张检测图像，向导会把它写进图像的输入端子。";
        private string _imagePath = string.Empty;
        private string _imageSizeText = "选择图像后这里显示尺寸（像素）。";
        private int _imageWidth;
        private int _imageHeight;
        private FlowNodeType _toolType = FlowNodeType.Dimension;
        private bool _useRoi = true;
        private int _roiX;
        private int _roiY;
        private int _roiWidth;
        private int _roiHeight;
        private string _selectedMetricLabel;
        private string _selectedOperator;
        private double _threshold;
        private string _projectName;
        private string _projectCode = "VISION-APP-01";
        private bool _autoAppendRecord;
        private string _generatedPath = string.Empty;
        private string _generatedSummary = string.Empty;

        public ApplicationWizardViewModel()
            : this(AppServices.ProjectService, AppServices.Log)
        {
        }

        public ApplicationWizardViewModel(IProjectService projectService, ILogService log)
        {
            _projectService = projectService ?? throw new ArgumentNullException("projectService");
            _log = log;

            Parameters = new BindingList<WizardParameterItem>();
            MetricLabels = JobMetricCatalog.Labels;
            OperatorOptions = JobRuleText.OperatorOptions;

            _selectedMetricLabel = JobMetricCatalog.LabelFromKey(JobMetricCatalog.DefaultKey);
            _selectedOperator = JobRuleText.ToText(JobRuleOperator.GreaterOrEqual);
            _threshold = 1;
            _projectName = "视觉应用_" + DateTime.Now.ToString("MMdd_HHmm");

            // 默认区域：跟随工程常见尺寸（同一台相机拍出的整幅图）
            _roiWidth = 640;
            _roiHeight = 480;

            RebuildParameters();
        }

        #region 步骤状态

        public int StepCount
        {
            get { return StepTitles.Length; }
        }

        public int CurrentStep
        {
            get { return _currentStep; }
            private set
            {
                int step = Math.Max(0, Math.Min(StepCount - 1, value));
                if (SetProperty(ref _currentStep, step))
                {
                    OnPropertyChanged("StepTitle", "StepHeader", "CanGoBack", "CanGoNext", "IsLastStep",
                        "ShowGenerate", "CanFinish");
                }
            }
        }

        public string StepTitle
        {
            get { return StepTitles[_currentStep]; }
        }

        public string StepHeader
        {
            get { return string.Format("第 {0}/{1} 步 · {2}", _currentStep + 1, StepCount, StepTitle); }
        }

        public bool CanGoBack
        {
            get { return _currentStep > 0; }
        }

        /// <summary>“下一步”是否可用：当前步骤的必填项已填。</summary>
        public bool CanGoNext
        {
            get
            {
                string reason;
                return ValidateStep(_currentStep, out reason);
            }
        }

        public bool IsLastStep
        {
            get { return _currentStep == StepCount - 1; }
        }

        public bool ShowGenerate
        {
            get { return _currentStep >= StepCount - 2; }
        }

        public bool CanFinish
        {
            get
            {
                string reason;
                return _currentStep == StepCount - 1 && ValidateAll(out reason);
            }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        /// <summary>进入下一步（校验不通过时返回 false，并在状态栏说明原因）。</summary>
        public bool GoNext()
        {
            if (_currentStep >= StepCount - 1)
            {
                return false;
            }

            string reason;
            if (!ValidateStep(_currentStep, out reason))
            {
                StatusText = "还不能进入下一步：" + reason;
                return false;
            }

            if (_currentStep == 1)
            {
                RebuildParameters();
            }

            CurrentStep = _currentStep + 1;
            StatusText = StepPrompts[_currentStep];
            return true;
        }

        public bool GoBack()
        {
            if (_currentStep <= 0)
            {
                return false;
            }

            CurrentStep = _currentStep - 1;
            StatusText = StepPrompts[_currentStep];
            return true;
        }

        private static readonly string[] StepPrompts =
        {
            "第 1 步：先选一张检测图像，向导会把它写进图像的输入端子。",
            "第 2 步：选择要用的检测工具，并框出只让工具看的区域（ROI，可关闭）。",
            "第 3 步：确认该工具的参数；这些值会原样写进生成的工具节点。",
            "第 4 步：从一个工具输出指标上定一条判定规则，生成流程最后的“结果判定”节点。",
            "第 5 步：给这个应用起名字，并决定每次判定后是否自动追加一条记录。",
            "第 6 步：确认摘要后点“生成并打开”，向导会创建工程、流程与 Job。"
        };

        #endregion

        #region 第 1 步：图像源

        public string ImagePath
        {
            get { return _imagePath; }
            set
            {
                if (SetProperty(ref _imagePath, value))
                {
                    RefreshImageInfo();
                    OnPropertyChanged("ImageFileText", "CanGoNext", "CanFinish", "ImageSizeText", "RoiText");
                }
            }
        }

        public string ImageFileText
        {
            get
            {
                return string.IsNullOrWhiteSpace(_imagePath) ? "（尚未选择图像）" : Path.GetFileName(_imagePath);
            }
        }

        /// <summary>
        /// 图像尺寸文字。注意：这里是纯只读计算，不在 getter 里改状态 / 发通知，
        /// 否则会被“属性变化 → 重算 → 属性变化”的循环拖成栈溢出。
        /// </summary>
        public string ImageSizeText
        {
            get { return _imageSizeText; }
        }

        private void RefreshImageInfo()
        {
            _imageSizeText = "选择图像后这里显示尺寸（像素）。";
            _imageWidth = 0;
            _imageHeight = 0;
            if (string.IsNullOrWhiteSpace(_imagePath) || !File.Exists(_imagePath))
            {
                return;
            }

            try
            {
                using (System.Drawing.Image image = System.Drawing.Image.FromFile(_imagePath))
                {
                    _imageWidth = image.Width;
                    _imageHeight = image.Height;
                    _imageSizeText = string.Format("{0} × {1} px", image.Width, image.Height);
                }

                // 默认区域不能超出图像范围
                _roiX = Math.Min(_roiX, Math.Max(0, _imageWidth - 2));
                _roiY = Math.Min(_roiY, Math.Max(0, _imageHeight - 2));
                _roiWidth = Math.Min(Math.Max(2, _roiWidth), Math.Max(2, _imageWidth - _roiX));
                _roiHeight = Math.Min(Math.Max(2, _roiHeight), Math.Max(2, _imageHeight - _roiY));
            }
            catch (Exception)
            {
                _imageSizeText = "图像尺寸读取失败（文件可能损坏或不是图片）。";
            }
        }

        #endregion

        #region 第 2 步：工具与检测区域

        /// <summary>可选工具（图像源与结果判定由向导自动生成，不出现在选项里）。
        /// 覆盖 QuickBuild 常用检测工具：计数 / 斑点 / 缺陷 / 卡尺 / 尺寸 / 圆查找 / 定位 / 识别 / 模板匹配。
        /// </summary>
        public static readonly FlowNodeType[] ToolOptions =
        {
            FlowNodeType.Dimension,
            FlowNodeType.Count,
            FlowNodeType.Blob,
            FlowNodeType.Defect,
            FlowNodeType.Caliper,
            FlowNodeType.Circle,
            FlowNodeType.Locate,
            FlowNodeType.Recognize,
            FlowNodeType.Pattern
        };

        public FlowNodeType ToolType
        {
            get { return _toolType; }
            set
            {
                if (SetProperty(ref _toolType, value))
                {
                    OnPropertyChanged("ToolTitle", "ToolDescription", "ToolTerminalsText");
                    RebuildParameters();
                    // 换工具后默认判定指标跟着换成该工具最主要的输出
                    SelectedMetricLabel = JobMetricCatalog.LabelFromKey(FlowCatalog.GetTerminals(value, TerminalDirection.Output)
                        .Where(t => t.DataType == TerminalDataType.Number)
                        .Select(t => t.Key)
                        .FirstOrDefault() ?? JobMetricCatalog.DefaultKey);
                }
            }
        }

        public string ToolTitle
        {
            get { return FlowCatalog.GetTitle(_toolType); }
        }

        public string ToolDescription
        {
            get { return FlowCatalog.GetDescription(_toolType); }
        }

        public string ToolTerminalsText
        {
            get { return FlowCatalog.DescribeTerminals(_toolType); }
        }

        public bool UseRoi
        {
            get { return _useRoi; }
            set
            {
                if (SetProperty(ref _useRoi, value))
                {
                    OnPropertyChanged("RoiText", "RoiEnabledText");
                }
            }
        }

        public int RoiX
        {
            get { return _roiX; }
            set { if (SetProperty(ref _roiX, Math.Max(0, value))) OnPropertyChanged("RoiText"); }
        }

        public int RoiY
        {
            get { return _roiY; }
            set { if (SetProperty(ref _roiY, Math.Max(0, value))) OnPropertyChanged("RoiText"); }
        }

        public int RoiWidth
        {
            get { return _roiWidth; }
            set { if (SetProperty(ref _roiWidth, Math.Max(1, value))) OnPropertyChanged("RoiText"); }
        }

        public int RoiHeight
        {
            get { return _roiHeight; }
            set { if (SetProperty(ref _roiHeight, Math.Max(1, value))) OnPropertyChanged("RoiText"); }
        }

        public string RoiEnabledText
        {
            get { return _useRoi ? "启用：工具只看框内区域" : "关闭：工具看整幅图像"; }
        }

        public string RoiText
        {
            get
            {
                return _useRoi
                    ? string.Format("({0}, {1}) {2} × {3} px", _roiX, _roiY, _roiWidth, _roiHeight)
                    : "不使用区域（整幅图像）";
            }
        }

        #endregion

        #region 第 3 步：工具参数

        public BindingList<WizardParameterItem> Parameters { get; private set; }

        private void RebuildParameters()
        {
            Parameters.RaiseListChangedEvents = false;
            Parameters.Clear();
            foreach (NodeParameterSpec spec in FlowCatalog.GetParameterSpecs(_toolType))
            {
                if (spec.Kind == NodeParameterKind.Number)
                {
                    Parameters.Add(new WizardParameterItem(spec, spec.DefaultNumber.ToString("F" + spec.Decimals),
                        spec.DefaultBool));
                }
                else
                {
                    Parameters.Add(new WizardParameterItem(spec, spec.DefaultText ?? string.Empty, spec.DefaultBool));
                }
            }

            Parameters.RaiseListChangedEvents = true;
            Parameters.ResetBindings();
            OnPropertyChanged("ParameterCount", "Parameters", "CanGoNext");
        }

        public int ParameterCount
        {
            get { return Parameters.Count; }
        }

        #endregion

        #region 第 4 步：判定规则

        public string[] MetricLabels { get; private set; }

        public string[] OperatorOptions { get; private set; }

        public string SelectedMetricLabel
        {
            get { return _selectedMetricLabel; }
            set
            {
                if (SetProperty(ref _selectedMetricLabel, value))
                {
                    OnPropertyChanged("RuleText", "CanGoNext", "CanFinish");
                }
            }
        }

        public string SelectedOperator
        {
            get { return _selectedOperator; }
            set
            {
                if (SetProperty(ref _selectedOperator, value))
                {
                    OnPropertyChanged("RuleText", "CanFinish");
                }
            }
        }

        public double Threshold
        {
            get { return _threshold; }
            set
            {
                if (SetProperty(ref _threshold, value))
                {
                    OnPropertyChanged("RuleText", "CanGoNext", "CanFinish");
                }
            }
        }

        /// <summary>当前规则（结果判定节点上要落的 JobRule）。</summary>
        public JobRule CurrentRule
        {
            get
            {
                return new JobRule(JobMetricCatalog.KeyFromLabel(_selectedMetricLabel),
                    JobRuleText.ParseOrFirst(_selectedOperator), _threshold);
            }
        }

        public string RuleText
        {
            get { return "判定：当 " + CurrentRule.Describe() + " 时判 PASS，否则 FAIL"; }
        }

        #endregion

        #region 第 5 步：输出与记录

        public string ProjectName
        {
            get { return _projectName; }
            set
            {
                if (SetProperty(ref _projectName, value))
                {
                    OnPropertyChanged("CanFinish", "JobName");
                }
            }
        }

        public string ProjectCode
        {
            get { return _projectCode; }
            set { SetProperty(ref _projectCode, value); }
        }

        public string JobName
        {
            get { return (string.IsNullOrWhiteSpace(_projectName) ? "视觉应用" : _projectName.Trim()) + "_Job"; }
        }

        public bool AutoAppendRecord
        {
            get { return _autoAppendRecord; }
            set { SetProperty(ref _autoAppendRecord, value); }
        }

        public string GeneratedPath
        {
            get { return _generatedPath; }
            private set { SetProperty(ref _generatedPath, value); }
        }

        public string GeneratedSummary
        {
            get { return _generatedSummary; }
            private set { SetProperty(ref _generatedSummary, value); }
        }

        #endregion

        #region 校验与生成

        private bool ValidateStep(int step, out string reason)
        {
            reason = null;
            switch (step)
            {
                case 0:
                    if (string.IsNullOrWhiteSpace(_imagePath))
                    {
                        reason = "请先选择一张检测图像。";
                        return false;
                    }

                    if (!File.Exists(_imagePath))
                    {
                        reason = "选中的图像文件不存在：" + _imagePath;
                        return false;
                    }

                    if (ImageSizeText.StartsWith("图像尺寸读取失败", StringComparison.Ordinal))
                    {
                        reason = "图像无法读取，请换一张图片。";
                        return false;
                    }

                    return true;
                case 1:
                    if (_useRoi && (_roiWidth < 2 || _roiHeight < 2))
                    {
                        reason = "检测区域太小，请给出至少 2 × 2 像素的区域。";
                        return false;
                    }

                    return true;
                case 2:
                    return true;
                case 3:
                    if (string.IsNullOrWhiteSpace(_selectedMetricLabel) || string.IsNullOrWhiteSpace(_selectedOperator))
                    {
                        reason = "请选择判定指标与运算符。";
                        return false;
                    }

                    return true;
                case 4:
                    if (string.IsNullOrWhiteSpace(_projectName))
                    {
                        reason = "请填写应用（工程）名称。";
                        return false;
                    }

                    return true;
                default:
                    return true;
            }
        }

        private bool ValidateAll(out string reason)
        {
            for (int step = 0; step < StepCount - 1; step++)
            {
                if (!ValidateStep(step, out reason))
                {
                    return false;
                }
            }

            reason = null;
            return true;
        }

        /// <summary>生成工程对象（不落盘，便于测试与预览）。</summary>
        public VisionProject BuildProject()
        {
            VisionProject project = _projectService.CreateNew(_projectName, _projectCode);
            project.ImagePath = _imagePath;
            project.Remark = string.Format("由应用向导生成：{0} + 结果判定（{1}）。",
                FlowCatalog.GetTitle(_toolType), CurrentRule.Describe());

            project.Rois.Clear();
            if (_useRoi)
            {
                project.Rois.Add(new RoiRegion
                {
                    Name = "ROI-1 向导区域",
                    X = _roiX,
                    Y = _roiY,
                    Width = _roiWidth,
                    Height = _roiHeight,
                    Enabled = true
                });
            }

            // 流程：图像源 → 检测工具 → 结果判定（三段式，和 QuickBuild 的 Job 结构一致）
            VisionFlow flow = new VisionFlow();
            FlowNode source = flow.AddNode(FlowNodeType.ImageSource, 60, 24);
            source.Title = "图像源";
            source.ImagePath = _imagePath;
            source.SetBool(FlowParamKeys.UseRoi, _useRoi);

            FlowNode tool = flow.AddNode(_toolType, 60, 116);
            foreach (WizardParameterItem item in Parameters)
            {
                if (item.Kind == NodeParameterKind.Bool)
                {
                    tool.SetBool(item.Key, item.Flag);
                }
                else if (item.Kind == NodeParameterKind.Choice)
                {
                    tool.SetText(item.Key, item.Text);
                }
                else
                {
                    tool.SetNumber(item.Key, item.NumberValue);
                }
            }

            FlowNode result = flow.AddNode(FlowNodeType.Result, 60, 208);
            JobRule rule = CurrentRule;
            result.SetText(FlowParamKeys.RuleMetric, JobMetricCatalog.LabelFromKey(rule.MetricKey));
            result.SetText(FlowParamKeys.RuleOperator, JobRuleText.ToText(rule.Operator));
            result.SetNumber(FlowParamKeys.RuleThreshold, rule.Threshold);

            string reason;
            flow.Connect(source.Id, tool.Id, out reason);
            flow.Connect(tool.Id, result.Id, out reason);
            flow.NormalizeGroups();

            project.Flow = flow;
            project.Job = new JobSetting
            {
                Name = JobName,
                RunMode = JobRunMode.Single,
                AutoAppendRecord = _autoAppendRecord
            };

            return project;
        }

        /// <summary>
        /// 生成并保存工程：写入 Data\Projects\{名称}.prj，并切到会话里打开。
        /// 返回保存路径；失败返回空字符串并写状态。
        /// </summary>
        public string Generate()
        {
            string reason;
            if (!ValidateAll(out reason))
            {
                StatusText = "还不能生成：" + reason;
                return string.Empty;
            }

            try
            {
                VisionProject project = BuildProject();
                string path = _projectService.GetDefaultProjectPath(project);
                _projectService.Save(project, path);
                AppServices.Session.SetProject(project, path);

                GeneratedPath = path;
                GeneratedSummary = string.Format("工程“{0}”已生成：图像源 → {1} → 结果判定（{2}），Job 名称 {3}。",
                    project.Name, FlowCatalog.GetTitle(_toolType), CurrentRule.Describe(), project.Job.Name);
                StatusText = "生成完成：" + path;
                CurrentStep = StepCount - 1;
                _log.Info("应用向导生成工程：" + path);
                return path;
            }
            catch (Exception ex)
            {
                StatusText = "生成失败：" + ex.Message;
                _log.Error("应用向导生成工程失败", ex);
                return string.Empty;
            }
        }

        /// <summary>取某一步的演示摘要（完成页显示）。</summary>
        public string BuildSummaryText()
        {
            return string.Format(
                "图像源：{0}{1}\r\n检测工具：{2}（{3} 个参数）\r\n检测区域：{4}\r\n判定规则：{5}\r\nJob：{6}（{7}）{8}",
                ImageFileText,
                string.IsNullOrWhiteSpace(_imagePath) ? string.Empty : string.Format("（{0}）", ImageSizeText),
                FlowCatalog.GetTitle(_toolType), Parameters.Count, RoiText, CurrentRule.Describe(),
                JobName, AutoAppendRecord ? "自动写记录" : "不写记录", string.Empty);
        }

        #endregion
    }
}
