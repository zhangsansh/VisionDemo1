using System;
using System.Windows.Forms;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>“系统设置 / 算法参数”页面。</summary>
    public partial class AlgorithmSettingUC : UserControl
    {
        private readonly SettingViewModel _vm;

        public AlgorithmSettingUC()
        {
            InitializeComponent();

            _vm = new SettingViewModel();
            BindCommands();
            BindData();
        }

        private void BindCommands()
        {
            btnApply.Click += (s, e) => _vm.SaveCommand.Execute(null);
            btnResetDefault.Click += (s, e) => _vm.ResetCommand.Execute(null);
            btnReload.Click += (s, e) => _vm.LoadCommand.Execute(null);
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
            txtOperator.DataBindings.Add("Text", _vm, "OperatorName", true, DataSourceUpdateMode.OnPropertyChanged);
            chkAutoSave.DataBindings.Add("Checked", _vm, "AutoSaveRecord", true, DataSourceUpdateMode.OnPropertyChanged);

            lblProject.DataBindings.Add("Text", _vm, "ProjectText", true, DataSourceUpdateMode.Never);
            lblStatus.DataBindings.Add("Text", _vm, "StatusText", true, DataSourceUpdateMode.Never);
        }
    }
}
