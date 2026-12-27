using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Input;
using VisionDemo1.BLL;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.ViewModels
{
    /// <summary>
    /// 图像处理与测量页 ViewModel：参数输入 → 调用 BLL 分析 → 结果位图 + 指标 + 记录归档。
    /// 视图不出现任何 OpenCV 调用。
    /// </summary>
    public class ImageAnalysisViewModel : ObservableObject
    {
        private readonly IVisionAnalysisService _vision;
        private readonly IRecordService _records;
        private readonly IProjectService _projectService;
        private readonly IDialogService _dialog;
        private readonly ILogService _log;
        private readonly VisionSession _session;

        private string _imagePath;
        private int _threshold = 128;
        private int _blurKernel = 5;
        private int _edgeLow = 50;
        private int _edgeHigh = 150;
        private double _minContourArea = 120;
        private double _pixelSizeMm = 0.05;
        private double _scoreThreshold = 60;
        private bool _useAdaptive;
        private bool _invertBinary;
        private bool _useRoi = true;
        private AnalysisResult _result;
        private string _statusText = "请先加载图像，再执行分析";
        private string _resultStatus = "待分析";
        private bool _isBusy;

        public ImageAnalysisViewModel()
        {
            _vision = AppServices.VisionService;
            _records = AppServices.RecordService;
            _projectService = AppServices.ProjectService;
            _dialog = AppServices.DialogService;
            _log = AppServices.Log;
            _session = AppServices.Session;

            Metrics = new BindingList<MetricItem>();

            LoadImageCommand = new RelayCommand(LoadImage);
            AnalyzeCommand = new RelayCommand(Analyze);
            SaveResultImageCommand = new RelayCommand(SaveResultImage);
            ResetCommand = new RelayCommand(Reset);

            _session.ProjectChanged += (s, e) => SyncFromProject();
            _session.AnalysisCompleted += (s, e) => SyncFromSessionResult();
            SyncFromProject();

            // 弹窗页面是在按钮点击时才创建：若本次会话已经算过结果，直接显示最近一次结果
            if (_session.LastResult != null)
            {
                SyncFromSessionResult();
            }
        }

        public BindingList<MetricItem> Metrics { get; private set; }

        public ICommand LoadImageCommand { get; private set; }

        public ICommand AnalyzeCommand { get; private set; }

        public ICommand SaveResultImageCommand { get; private set; }

        public ICommand ResetCommand { get; private set; }

        public string ImagePath
        {
            get { return _imagePath; }
            set { if (SetProperty(ref _imagePath, value)) OnPropertyChanged("ImageName"); }
        }

        public string ImageName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_imagePath))
                {
                    return "（未加载图像）";
                }

                try
                {
                    return System.IO.Path.GetFileName(_imagePath);
                }
                catch
                {
                    return _imagePath;
                }
            }
        }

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

        public bool UseRoi
        {
            get { return _useRoi; }
            set { SetProperty(ref _useRoi, value); }
        }

        public AnalysisResult Result
        {
            get { return _result; }
            private set
            {
                if (SetProperty(ref _result, value))
                {
                    OnPropertyChanged("SourceImage", "ProcessedImage", "HasResult");
                }
            }
        }

        public Image SourceImage
        {
            get { return _result == null ? null : _result.SourceImage; }
        }

        public Image ProcessedImage
        {
            get { return _result == null ? null : _result.ProcessedImage; }
        }

        public bool HasResult
        {
            get { return _result != null; }
        }

        public string StatusText
        {
            get { return _statusText; }
            set { SetProperty(ref _statusText, value); }
        }

        public string ResultStatus
        {
            get { return _resultStatus; }
            set { SetProperty(ref _resultStatus, value); }
        }

        public bool IsBusy
        {
            get { return _isBusy; }
            set { SetProperty(ref _isBusy, value); }
        }

        public bool HasProject
        {
            get { return _session.CurrentProject != null; }
        }

        #region 会话同步

        private void SyncFromProject()
        {
            VisionProject project = _session.CurrentProject;
            OnPropertyChanged("HasProject");

            // 工程切换后上一轮结果已失效（位图被会话释放），必须清空视图
            Result = null;
            Metrics.Clear();
            Metrics.ResetBindings();
            ResultStatus = "待分析";

            if (project == null)
            {
                StatusText = "当前没有打开的工程，请先在“工程列表”新建或打开工程。";
                return;
            }

            AlgorithmParameter p = project.Parameter ?? new AlgorithmParameter();
            Threshold = p.Threshold;
            BlurKernel = p.BlurKernel;
            EdgeLow = p.EdgeLow;
            EdgeHigh = p.EdgeHigh;
            MinContourArea = p.MinContourArea;
            PixelSizeMm = p.PixelSizeMm;
            ScoreThreshold = p.ScoreThreshold;
            UseAdaptive = p.UseAdaptiveThreshold;
            InvertBinary = p.InvertBinary;

            ImagePath = project.ImagePath;
            StatusText = string.IsNullOrWhiteSpace(ImagePath)
                ? "工程已打开，请先加载待检测图像。"
                : "已同步工程参数，可点击“执行分析”。";
        }

        /// <summary>其他页面（或测试入口）产生分析结果后，本页同步展示。</summary>
        private void SyncFromSessionResult()
        {
            AnalysisResult latest = _session.LastResult;
            if (latest == null || ReferenceEquals(latest, _result))
            {
                return;
            }

            Result = latest;
            UpdateMetrics(latest);
            ResultStatus = latest.Metrics.IsOk ? "OK" : "NG";
            StatusText = latest.Message;
        }

        #endregion

        private AlgorithmParameter BuildParameter()
        {
            return new AlgorithmParameter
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
        }

        private void LoadImage()
        {
            string initial = null;
            if (!string.IsNullOrWhiteSpace(ImagePath))
            {
                try
                {
                    initial = System.IO.Path.GetDirectoryName(ImagePath);
                }
                catch
                {
                    initial = null;
                }
            }

            string path = _dialog.OpenFile("选择待检测图像", AppPaths.ImageFilter, initial);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            ImagePath = path;
            if (_session.CurrentProject != null)
            {
                _session.CurrentProject.ImagePath = path;
                _session.IsDirty = true;
            }

            _log.Info("加载图像：" + path);
            StatusText = "图像已加载，可点击“执行分析”。";
        }

        private void Analyze()
        {
            if (string.IsNullOrWhiteSpace(ImagePath))
            {
                _dialog.ShowWarning("请先加载待检测图像。");
                return;
            }

            VisionProject project = _session.CurrentProject;
            RoiRegion roi = UseRoi && project != null ? project.GetActiveRoi() : null;

            try
            {
                IsBusy = true;
                Stopwatch watch = Stopwatch.StartNew();

                AnalysisResult result = _vision.Analyze(ImagePath, BuildParameter(), roi);
                watch.Stop();

                // 参数回写工程，保证“保存工程”能记录本次使用的算法参数
                if (project != null)
                {
                    project.Parameter = BuildParameter();
                    project.ImagePath = ImagePath;
                    _session.IsDirty = true;
                }

                Result = result;
                UpdateMetrics(result);
                _session.SetResult(result);

                ResultStatus = result.Metrics.IsOk ? "OK" : "NG";
                StatusText = string.Format("{0}，耗时 {1} ms", result.Message, watch.ElapsedMilliseconds);
                _log.Info(string.Format("分析完成：{0}，评分 {1:F1}，{2}",
                    System.IO.Path.GetFileName(ImagePath), result.Metrics.Score, ResultStatus));

                SaveRecordIfNeeded(project, result);
            }
            catch (Exception ex)
            {
                _log.Error("执行分析失败", ex);
                StatusText = "分析失败：" + ex.Message;
                _dialog.ShowError("执行分析失败：\r\n" + ex.Message);
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void SaveRecordIfNeeded(VisionProject project, AnalysisResult result)
        {
            if (project == null)
            {
                return;
            }

            AppSetting setting = _projectService.GetSetting();
            if (!setting.AutoSaveRecord)
            {
                return;
            }

            try
            {
                _records.Append(AnalysisRecord.FromResult(project.Id, project.Name, result));
            }
            catch (Exception ex)
            {
                _log.Error("写入检测记录失败", ex);
            }
        }

        private void SaveResultImage()
        {
            if (_result == null || _result.ProcessedImage == null)
            {
                _dialog.ShowWarning("还没有分析结果可保存。");
                return;
            }

            string fileName = System.IO.Path.GetFileNameWithoutExtension(ImagePath) + "_result.png";
            string path = _dialog.SaveFile("保存分析结果图像", "PNG 图像 (*.png)|*.png|JPEG 图像 (*.jpg)|*.jpg", fileName, null);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                _vision.SaveBitmap(new Bitmap(_result.ProcessedImage), path);
                _log.Info("保存结果图像：" + path);
                StatusText = "结果图像已保存：" + path;
            }
            catch (Exception ex)
            {
                _log.Error("保存结果图像失败", ex);
                _dialog.ShowError("保存失败：" + ex.Message);
            }
        }

        private void Reset()
        {
            Result = null;
            Metrics.Clear();
            ResultStatus = "待分析";
            StatusText = "已清空分析结果。";
            _session.SetResult(null);
        }

        private void UpdateMetrics(AnalysisResult result)
        {
            VisionMetrics m = result.Metrics;
            Metrics.RaiseListChangedEvents = false;
            Metrics.Clear();
            Metrics.Add(new MetricItem("灰度均值", m.Mean.ToString("F2"), "-", "整体亮度水平"));
            Metrics.Add(new MetricItem("灰度标准差", m.StdDev.ToString("F2"), "-", "对比度，越大差异越明显"));
            Metrics.Add(new MetricItem("灰度最小/最大", string.Format("{0:F0} / {1:F0}", m.MinGray, m.MaxGray), "-", "动态范围"));
            Metrics.Add(new MetricItem("边缘密度", m.EdgeDensity.ToString("F3"), "%", "Canny 边缘像素占比"));
            Metrics.Add(new MetricItem("轮廓数量", m.ContourCount.ToString(), "个", "面积 ≥ " + MinContourArea.ToString("F0") + " px²"));
            Metrics.Add(new MetricItem("轮廓宽度", m.RectWidthMm.ToString("F3"), "mm", "最小外接矩形"));
            Metrics.Add(new MetricItem("轮廓高度", m.RectHeightMm.ToString("F3"), "mm", "最小外接矩形"));
            Metrics.Add(new MetricItem("轮廓面积", m.LargestAreaMm2.ToString("F3"), "mm²", "最大轮廓"));
            Metrics.Add(new MetricItem("轮廓周长", m.PerimeterMm.ToString("F3"), "mm", "最大轮廓"));
            Metrics.Add(new MetricItem("圆度", m.Circularity.ToString("F3"), "-", "4πA/P²，1 为理想圆"));
            Metrics.Add(new MetricItem("质心坐标", string.Format("({0:F1}, {1:F1})", m.CentroidX, m.CentroidY), "px", "相对分析区域"));
            Metrics.Add(new MetricItem("综合评分", m.Score.ToString("F1"), "分", m.IsOk ? "OK" : "NG"));
            Metrics.RaiseListChangedEvents = true;
            Metrics.ResetBindings();
        }
    }
}
