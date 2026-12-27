using System;
using System.Drawing;
using System.Windows.Forms;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>“数据管理 / 检测记录”页面。</summary>
    public partial class RecordListUC : UserControl
    {
        private readonly RecordViewModel _vm;

        public RecordListUC()
        {
            InitializeComponent();

            _vm = new RecordViewModel();
            BindCommands();
            BindData();
        }

        private void BindCommands()
        {
            btnQuery.Click += (s, e) => _vm.QueryCommand.Execute(null);
            btnToday.Click += (s, e) => _vm.TodayCommand.Execute(null);
            btnExport.Click += (s, e) => _vm.ExportCommand.Execute(null);
            btnClear.Click += (s, e) => _vm.ClearCommand.Execute(null);
        }

        private void BindData()
        {
            dtpFrom.DataBindings.Add("Value", _vm, "FromDate", true, DataSourceUpdateMode.OnPropertyChanged);
            dtpTo.DataBindings.Add("Value", _vm, "ToDate", true, DataSourceUpdateMode.OnPropertyChanged);
            chkOkOnly.DataBindings.Add("Checked", _vm, "OkOnly", true, DataSourceUpdateMode.OnPropertyChanged);

            dgvRecords.AutoGenerateColumns = false;
            dgvRecords.DataSource = _vm.RecordList;

            _vm.PropertyChanged += (s, e) =>
            {
                switch (e.PropertyName)
                {
                    case "TotalText":
                        lblTotal.Text = "记录数：" + _vm.TotalText;
                        break;
                    case "OkRateText":
                        lblOkRate.Text = "合格率：" + _vm.OkRateText;
                        break;
                    case "AvgScoreText":
                        lblAvgScore.Text = "平均评分：" + _vm.AvgScoreText;
                        break;
                    case "AvgElapsedText":
                        lblAvgElapsed.Text = "平均耗时：" + _vm.AvgElapsedText;
                        break;
                    case "StatusText":
                        lblStatus.Text = _vm.StatusText;
                        break;
                    case "ProjectText":
                        lblProject.Text = _vm.ProjectText;
                        break;
                }
            };

            lblTotal.Text = "记录数：" + _vm.TotalText;
            lblOkRate.Text = "合格率：" + _vm.OkRateText;
            lblAvgScore.Text = "平均评分：" + _vm.AvgScoreText;
            lblAvgElapsed.Text = "平均耗时：" + _vm.AvgElapsedText;
            lblStatus.Text = _vm.StatusText;
            lblProject.Text = _vm.ProjectText;

            dgvRecords.CellFormatting += (s, e) =>
            {
                if (dgvRecords.Columns[e.ColumnIndex].DataPropertyName == "ResultText")
                {
                    string value = e.Value as string;
                    e.CellStyle.ForeColor = value == "NG" ? Color.Firebrick : Color.SeaGreen;
                    e.CellStyle.Font = new Font(dgvRecords.Font, FontStyle.Bold);
                }
            };
        }
    }
}
