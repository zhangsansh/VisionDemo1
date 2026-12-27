using System;
using System.Drawing;
using System.Windows.Forms;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>“视觉分析 / 图像处理与测量”页面。</summary>
    public partial class ImageAnalysisUC : UserControl
    {
        private readonly ImageAnalysisViewModel _vm;

        public ImageAnalysisUC()
        {
            InitializeComponent();

            _vm = new ImageAnalysisViewModel();
            BindCommands();
            BindData();

            // 页面（弹窗）在结果已存在时才创建：补一次首帧图像，避免“有指标但图像空白”
            if (_vm.SourceImage != null)
            {
                pbSource.Image = _vm.SourceImage;
            }

            if (_vm.ProcessedImage != null)
            {
                pbProcessed.Image = _vm.ProcessedImage;
            }
        }

        private void BindCommands()
        {
            btnLoadImage.Click += (s, e) => _vm.LoadImageCommand.Execute(null);
            btnAnalyze.Click += (s, e) => _vm.AnalyzeCommand.Execute(null);
            btnSaveResult.Click += (s, e) => _vm.SaveResultImageCommand.Execute(null);
            btnReset.Click += (s, e) => _vm.ResetCommand.Execute(null);
        }

        private void BindData()
        {
            nudThreshold.DataBindings.Add("Value", _vm, "Threshold", true, DataSourceUpdateMode.OnPropertyChanged);
            nudBlur.DataBindings.Add("Value", _vm, "BlurKernel", true, DataSourceUpdateMode.OnPropertyChanged);
            nudEdgeLow.DataBindings.Add("Value", _vm, "EdgeLow", true, DataSourceUpdateMode.OnPropertyChanged);
            nudEdgeHigh.DataBindings.Add("Value", _vm, "EdgeHigh", true, DataSourceUpdateMode.OnPropertyChanged);
            nudMinArea.DataBindings.Add("Value", _vm, "MinContourArea", true, DataSourceUpdateMode.OnPropertyChanged);
            nudPixel.DataBindings.Add("Value", _vm, "PixelSizeMm", true, DataSourceUpdateMode.OnPropertyChanged);
            nudScore.DataBindings.Add("Value", _vm, "ScoreThreshold", true, DataSourceUpdateMode.OnPropertyChanged);
            chkAdaptive.DataBindings.Add("Checked", _vm, "UseAdaptive", true, DataSourceUpdateMode.OnPropertyChanged);
            chkInvert.DataBindings.Add("Checked", _vm, "InvertBinary", true, DataSourceUpdateMode.OnPropertyChanged);
            chkUseRoi.DataBindings.Add("Checked", _vm, "UseRoi", true, DataSourceUpdateMode.OnPropertyChanged);

            dgvMetrics.AutoGenerateColumns = false;
            dgvMetrics.DataSource = _vm.Metrics;

            lblStatus.DataBindings.Add("Text", _vm, "StatusText", true, DataSourceUpdateMode.Never);
            lblImageName.DataBindings.Add("Text", _vm, "ImageName", true, DataSourceUpdateMode.Never);
            lblResult.DataBindings.Add("Text", _vm, "ResultStatus", true, DataSourceUpdateMode.Never);

            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "SourceImage")
                {
                    ReplaceImage(pbSource, _vm.SourceImage);
                }
                else if (e.PropertyName == "ProcessedImage")
                {
                    ReplaceImage(pbProcessed, _vm.ProcessedImage);
                }
                else if (e.PropertyName == "ResultStatus")
                {
                    lblResult.ForeColor = _vm.ResultStatus == "OK"
                        ? Color.SeaGreen
                        : (_vm.ResultStatus == "NG" ? Color.Firebrick : Color.DimGray);
                }
                else if (e.PropertyName == "IsBusy")
                {
                    btnAnalyze.Enabled = !_vm.IsBusy;
                    Cursor = _vm.IsBusy ? Cursors.WaitCursor : Cursors.Default;
                }
            };
        }

        /// <summary>PictureBox 显示共享的位图对象，这里不释放（所有权归 AnalysisResult）。</summary>
        private static void ReplaceImage(PictureBox box, Image image)
        {
            box.Image = image;
            box.Invalidate();
        }
    }
}
