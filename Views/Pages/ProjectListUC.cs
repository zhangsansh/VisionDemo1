using System;
using System.ComponentModel;
using System.Windows.Forms;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>
    /// 一级菜单“工程管理 / 工程列表”页面（视图层）。
    /// 只做控件绑定，所有业务都在 ProjectListViewModel 中完成。
    /// </summary>
    public partial class ProjectListUC : UserControl
    {
        private readonly ProjectListViewModel _vm;

        public ProjectListUC()
        {
            InitializeComponent();

            _vm = new ProjectListViewModel();
            BindCommands();
            BindView();

            _vm.Projects.ListChanged += (s, e) => RebuildList();
            RebuildList();
        }

        private void BindCommands()
        {
            btnNew.Click += (s, e) => _vm.NewCommand.Execute(null);
            btnOpen.Click += (s, e) => _vm.OpenCommand.Execute(null);
            btnDelete.Click += (s, e) => _vm.DeleteCommand.Execute(null);
            btnRefresh.Click += (s, e) => _vm.RefreshCommand.Execute(null);
            btnOpenFolder.Click += (s, e) => _vm.OpenFolderCommand.Execute(null);
        }

        private void BindView()
        {
            _vm.PropertyChanged += (s, e) =>
            {
                if (e.PropertyName == "StatusText")
                {
                    lblStatus.Text = _vm.StatusText;
                }
                else if (e.PropertyName == "SelectedDetail")
                {
                    lblDetail.Text = _vm.SelectedDetail;
                }
            };

            lblStatus.Text = _vm.StatusText;
            lblDetail.Text = _vm.SelectedDetail;

            lvProjects.SelectedIndexChanged += (s, e) =>
            {
                _vm.SelectedItem = lvProjects.SelectedIndices.Count > 0
                    ? lvProjects.Items[lvProjects.SelectedIndices[0]].Tag as Models.ProjectListItem
                    : null;
            };

            lvProjects.DoubleClick += (s, e) =>
            {
                if (_vm.SelectedItem != null)
                {
                    _vm.OpenProject(_vm.SelectedItem.FilePath);
                }
            };
        }

        private void RebuildList()
        {
            lvProjects.BeginUpdate();
            try
            {
                lvProjects.Items.Clear();
                foreach (Models.ProjectListItem item in _vm.Projects)
                {
                    ListViewItem row = new ListViewItem(item.Name);
                    row.SubItems.Add(item.Code);
                    row.SubItems.Add(item.ModifyTimeText);
                    row.SubItems.Add(item.FilePath);
                    row.Tag = item;
                    if (!item.Exists)
                    {
                        row.ForeColor = System.Drawing.Color.Gray;
                    }

                    lvProjects.Items.Add(row);
                }
            }
            finally
            {
                lvProjects.EndUpdate();
            }
        }
    }
}
