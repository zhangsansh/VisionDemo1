using System;
using System.ComponentModel;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 算法参数页 ViewModel：维护工程级算法参数与运行配置（操作员、自动归档）。
    /// </summary>
    public class SettingViewModel : ObservableObject
    {
        private readonly IProjectService _projectService;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private int _threshold = 128;
        private int _blurKernel = 5;
        private int _edgeLow = 50;
        private int _edgeHigh = 150;
        private double _minContourArea = 120;
        private double _pixelSizeMm = 0.05;
        private double _scoreThreshold = 60;
        private bool _useAdaptive;
        private bool _invertBinary;
        private string _operatorName;
        private bool _autoSaveRecord = true;
        private string _statusText = "参数修改后请点击“应用并保存”";

        public SettingViewModel()
        {
            _projectService = AppServices.ProjectService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            SaveCommand = new RelayCommand(Save);
            ResetCommand = new RelayCommand(ResetDefault);
            LoadCommand = new RelayCommand(LoadFromProject);

            _session.ProjectChanged += (s, e) => LoadFromProject();
            LoadFromProject();
        }

        public ICommand SaveCommand { get; private set; }

        public ICommand ResetCommand { get; private set; }

        public ICommand LoadCommand { get; private set; }

        public int Threshold
        {
            get { return _threshold; }
            set { SetProperty(ref _threshold, value); }
        }

        public int BlurKernel
        {
            get { return _blurKernel; }
            set { SetProperty(ref _blurKernel, value); }
        }

        public int EdgeLow
        {
            get { return _edgeLow; }
            set { SetProperty(ref _edgeLow, value); }
        }

        public int EdgeHigh
        {
            get { return _edgeHigh; }
            set { SetProperty(ref _edgeHigh, value); }
        }

        public double MinContourArea
        {
            get { return _minContourArea; }
            set { SetProperty(ref _minContourArea, value); }
        }

        public double PixelSizeMm
        {
            get { return _pixelSizeMm; }
            set { SetProperty(ref _pixelSizeMm, value); }
        }

        public double ScoreThreshold
        {
            get { return _scoreThreshold; }
            set { SetProperty(ref _scoreThreshold, value); }
        }

        public bool UseAdaptive
        {
            get { return _useAdaptive; }
            set { SetProperty(ref _useAdaptive, value); }
        }

        public bool InvertBinary
        {
            get { return _invertBinary; }
            set { SetProperty(ref _invertBinary, value); }
        }

        public string OperatorName
        {
            get { return _operatorName; }
            set { SetProperty(ref _operatorName, value); }
        }

        public bool AutoSaveRecord
        {
            get { return _autoSaveRecord; }
            set { SetProperty(ref _autoSaveRecord, value); }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public string ProjectText
        {
            get
            {
                VisionProject project = _session.CurrentProject;
                return project == null ? "当前工程：无（参数将只保存到本机设置）" : "当前工程：" + project.Name;
            }
        }

        public void LoadFromProject()
        {
            OnPropertyChanged("ProjectText");
            AppSetting setting = _projectService.GetSetting();
            OperatorName = setting.OperatorName;
            AutoSaveRecord = setting.AutoSaveRecord;

            VisionProject project = _session.CurrentProject;
            if (project == null || project.Parameter == null)
            {
                StatusText = "当前没有打开的工程，可直接维护本机运行配置。";
                return;
            }

            AlgorithmParameter p = project.Parameter;
            Threshold = p.Threshold;
            BlurKernel = p.BlurKernel;
            EdgeLow = p.EdgeLow;
            EdgeHigh = p.EdgeHigh;
            MinContourArea = p.MinContourArea;
            PixelSizeMm = p.PixelSizeMm;
            ScoreThreshold = p.ScoreThreshold;
            UseAdaptive = p.UseAdaptiveThreshold;
            InvertBinary = p.InvertBinary;
            StatusText = "已载入工程参数。";
        }

        private void Save()
        {
            try
            {
                AppSetting setting = _projectService.GetSetting();
                setting.OperatorName = string.IsNullOrWhiteSpace(OperatorName) ? "操作员" : OperatorName.Trim();
                setting.AutoSaveRecord = AutoSaveRecord;
                _projectService.SaveSetting(setting);

                VisionProject project = _session.CurrentProject;
                if (project == null)
                {
                    StatusText = "本机运行配置已保存（当前无工程参数需要保存）。";
                    return;
                }

                project.Parameter = new AlgorithmParameter
                {
                    Threshold = Threshold,
                    BlurKernel = BlurKernel,
                    EdgeLow = EdgeLow,
                    EdgeHigh = EdgeHigh,
                    MinContourArea = MinContourArea,
                    PixelSizeMm = PixelSizeMm,
                    ScoreThreshold = ScoreThreshold,
                    UseAdaptiveThreshold = UseAdaptive,
                    InvertBinary = InvertBinary
                };

                _session.IsDirty = true;

                if (!string.IsNullOrWhiteSpace(_session.CurrentProjectPath))
                {
                    _projectService.Save(project, _session.CurrentProjectPath);
                    _session.MarkSaved(_session.CurrentProjectPath);
                    StatusText = "参数已应用并写入工程文件：" + _session.CurrentProjectPath;
                }
                else
                {
                    StatusText = "参数已应用（工程尚未保存，请到“工程属性”页保存工程）。";
                }

                _log.Info("算法参数已更新：" + project.Name);
                _session.NotifyProjectInfoChanged();
            }
            catch (Exception ex)
            {
                _log.Error("保存算法参数失败", ex);
                _dialog.ShowError("保存失败：" + ex.Message);
            }
        }

        private void ResetDefault()
        {
            AlgorithmParameter defaults = new AlgorithmParameter();
            Threshold = defaults.Threshold;
            BlurKernel = defaults.BlurKernel;
            EdgeLow = defaults.EdgeLow;
            EdgeHigh = defaults.EdgeHigh;
            MinContourArea = defaults.MinContourArea;
            PixelSizeMm = defaults.PixelSizeMm;
            ScoreThreshold = defaults.ScoreThreshold;
            UseAdaptive = defaults.UseAdaptiveThreshold;
            InvertBinary = defaults.InvertBinary;
            StatusText = "已恢复默认参数，点击“应用并保存”生效。";
        }
    }
}
