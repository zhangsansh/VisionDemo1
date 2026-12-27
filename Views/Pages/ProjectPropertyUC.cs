using System;
using System.Windows.Forms;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>“工程管理 / 工程属性”页面：工程基本信息与 ROI 维护。</summary>
    public partial class ProjectPropertyUC : UserControl
    {
        private readonly ProjectPropertyViewModel _vm;

        public ProjectPropertyUC()
        {
            InitializeComponent();

            _vm = new ProjectPropertyViewModel();
            BindCommands();
            BindData();
        }

        private void BindCommands()
        {
            btnSave.Click += (s, e) => _vm.SaveCommand.Execute(null);
            btnReload.Click += (s, e) => _vm.ReloadCommand.Execute(null);
            btnBrowseImage.Click += (s, e) => _vm.BrowseImageCommand.Execute(null);
            btnAddRoi.Click += (s, e) => _vm.AddRoiCommand.Execute(null);
            btnRemoveRoi.Click += (s, e) => _vm.RemoveRoiCommand.Execute(null);
        }

        private void BindData()
        {
            // 双向绑定：VM 属性变化自动刷新控件，控件编辑自动回写 VM（MVVM 绑定）
            txtName.DataBindings.Add("Text", _vm, "ProjectName", true, DataSourceUpdateMode.OnPropertyChanged);
            txtCode.DataBindings.Add("Text", _vm, "ProjectCode", true, DataSourceUpdateMode.OnPropertyChanged);
            txtImage.DataBindings.Add("Text", _vm, "ImagePath", true, DataSourceUpdateMode.OnPropertyChanged);
            txtRemark.DataBindings.Add("Text", _vm, "Remark", true, DataSourceUpdateMode.OnPropertyChanged);
            nudPixel.DataBindings.Add("Value", _vm, "PixelSizeMm", true, DataSourceUpdateMode.OnPropertyChanged);
            lblProjectId.DataBindings.Add("Text", _vm, "ProjectIdText", true, DataSourceUpdateMode.Never);
            lblStatus.DataBindings.Add("Text", _vm, "StatusText", true, DataSourceUpdateMode.Never);

            dgvRoi.AutoGenerateColumns = false;
            dgvRoi.DataSource = _vm.RoiList;
            dgvRoi.SelectionChanged += (s, e) =>
            {
                _vm.SelectedRoi = dgvRoi.CurrentRow == null
                    ? null
                    : dgvRoi.CurrentRow.DataBoundItem as Models.RoiRegion;
            };

            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "HasProject")
                {
                    btnSave.Enabled = _vm.HasProject;
                }
            };

            btnSave.Enabled = _vm.HasProject;
        }
    }
}
