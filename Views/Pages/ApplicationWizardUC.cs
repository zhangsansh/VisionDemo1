using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using VisionDemo1.Common;
using VisionDemo1.Models;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Views.Pages
{
    /// <summary>
    /// 应用向导页面（对照 VisionPro 的 Application Wizard）：
    /// 左侧步骤条 + 右侧单步表单 + 底部导航，最后一步一次性生成工程 / 流程 / Job。
    /// 表单控件全部在 BuildStep 里按步骤动态创建，避免一个巨型 Designer 文件。
    /// </summary>
    public partial class ApplicationWizardUC : UserControl
    {
        private readonly ApplicationWizardViewModel _vm;
        private readonly List<Button> _stepButtons = new List<Button>();

        // 跨步骤需要回读的控件（切换步骤时重建）
        private TextBox txtImagePath;
        private Label lblImageSize;
        private ComboBox cboTool;
        private CheckBox chkUseRoi;
        private NumericUpDown numRoiX;
        private NumericUpDown numRoiY;
        private NumericUpDown numRoiW;
        private NumericUpDown numRoiH;
        private ComboBox cboMetric;
        private ComboBox cboOperator;
        private NumericUpDown numThreshold;
        private Label lblRule;
        private TextBox txtProjectName;
        private TextBox txtProjectCode;
        private CheckBox chkAutoRecord;
        private Label lblSummary;

        public ApplicationWizardUC()
        {
            InitializeComponent();
            _vm = new ApplicationWizardViewModel();
            _vm.PropertyChanged += (s, e) => RefreshChrome();

            InitStepList();
            BindButtons();
            ShowStep(_vm.CurrentStep);
            RefreshChrome();
        }

        /// <summary>供自动化测试/宿主读取的 ViewModel。</summary>
        public ApplicationWizardViewModel ViewModel
        {
            get { return _vm; }
        }

        private void InitStepList()
        {
            for (int i = 0; i < ApplicationWizardViewModel.StepTitles.Length; i++)
            {
                listSteps.Items.Add((i + 1) + ". " + ApplicationWizardViewModel.StepTitles[i]);
            }

            listSteps.DrawItem += DrawStepItem;
            listSteps.SelectedIndexChanged += (s, e) =>
            {
                // 只允许“回看”已经走过的步骤，避免跳过校验直接跳到完成页
                if (listSteps.SelectedIndex > _vm.CurrentStep)
                {
                    listSteps.SelectedIndex = _vm.CurrentStep;
                }
            };
        }

        private void DrawStepItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= listSteps.Items.Count)
            {
                return;
            }

            bool current = e.Index == _vm.CurrentStep;
            bool passed = e.Index < _vm.CurrentStep;
            using (SolidBrush back = new SolidBrush(current ? Color.FromArgb(219, 235, 252) : Color.FromArgb(246, 247, 249)))
            {
                e.Graphics.FillRectangle(back, e.Bounds);
            }

            if (current)
            {
                using (SolidBrush accent = new SolidBrush(Color.FromArgb(47, 110, 168)))
                {
                    e.Graphics.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 3, 4, e.Bounds.Height - 6);
                }
            }

            Color color = current
                ? Color.FromArgb(30, 90, 150)
                : (passed ? Color.FromArgb(90, 96, 108) : Color.FromArgb(150, 155, 165));
            using (Font font = new Font("Microsoft YaHei UI", 9F, current ? FontStyle.Bold : FontStyle.Regular))
            using (SolidBrush brush = new SolidBrush(color))
            {
                e.Graphics.DrawString(listSteps.Items[e.Index].ToString(), font, brush,
                    new PointF(e.Bounds.X + 12, e.Bounds.Y + 8));
            }
        }

        private void BindButtons()
        {
            btnBack.Click += (s, e) =>
            {
                if (_vm.GoBack())
                {
                    ShowStep(_vm.CurrentStep);
                }
            };

            btnNext.Click += (s, e) =>
            {
                if (_vm.GoNext())
                {
                    ShowStep(_vm.CurrentStep);
                }
            };

            btnGenerate.Click += (s, e) => Generate();
        }

        /// <summary>刷新步骤条、按钮可用性与底部状态（ViewModel 变化时统一走这里）。</summary>
        private void RefreshChrome()
        {
            lblStepHeader.Text = _vm.StepHeader;
            lblStatus.Text = _vm.StatusText;
            btnBack.Enabled = _vm.CanGoBack;
            btnNext.Visible = !_vm.IsLastStep;
            btnNext.Enabled = _vm.CanGoNext;
            btnGenerate.Visible = _vm.ShowGenerate;
            btnGenerate.Enabled = _vm.CanFinish;

            if (listSteps.SelectedIndex != _vm.CurrentStep && _vm.CurrentStep < listSteps.Items.Count)
            {
                listSteps.SelectedIndex = _vm.CurrentStep;
            }

            listSteps.Invalidate();
        }

        private void ShowStep(int step)
        {
            panelContent.SuspendLayout();
            foreach (Control control in panelContent.Controls.Cast<Control>().ToList())
            {
                control.Dispose();
            }

            panelContent.Controls.Clear();

            TableLayoutPanel table = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                ColumnCount = 2,
                Padding = new Padding(0),
                BackColor = Color.White
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150));
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            switch (step)
            {
                case 0:
                    BuildImageStep(table);
                    break;
                case 1:
                    BuildToolStep(table);
                    break;
                case 2:
                    BuildParameterStep(table);
                    break;
                case 3:
                    BuildRuleStep(table);
                    break;
                case 4:
                    BuildOutputStep(table);
                    break;
                default:
                    BuildFinishStep(table);
                    break;
            }

            panelContent.Controls.Add(table);
            panelContent.ResumeLayout();
            RefreshChrome();
        }

        #region 各步骤表单

        private void BuildImageStep(TableLayoutPanel table)
        {
            AddRow(table, "检测图像");
            FlowLayoutPanel picker = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 6)
            };
            txtImagePath = new TextBox
            {
                Width = 340,
                ReadOnly = true,
                Text = _vm.ImagePath
            };
            Button browse = new Button { Text = "选择图像…", Width = 96, Height = 26, Margin = new Padding(6, 0, 0, 0) };
            browse.Click += (s, e) =>
            {
                string initial = AppPaths.DataDirectory;
                if (!string.IsNullOrWhiteSpace(_vm.ImagePath) && File.Exists(_vm.ImagePath))
                {
                    initial = Path.GetDirectoryName(_vm.ImagePath);
                }

                string path = AppServices.DialogService.OpenFile("选择检测图像", AppPaths.ImageFilter, initial);
                if (string.IsNullOrWhiteSpace(path))
                {
                    return;
                }

                _vm.ImagePath = path;
                if (txtImagePath != null)
                {
                    txtImagePath.Text = path;
                }

                if (lblImageSize != null)
                {
                    lblImageSize.Text = _vm.ImageSizeText;
                }

                RefreshChrome();
            };
            Button demo = new Button { Text = "用示例图像", Width = 92, Height = 26, Margin = new Padding(6, 0, 0, 0) };
            demo.Click += (s, e) =>
            {
                string path = Path.Combine(AppPaths.DataDirectory, "demo_vision.png");
                if (!File.Exists(path))
                {
                    _vm.StatusText = "未找到示例图像：" + path + "（可先运行一次主程序生成演示图）。";
                    return;
                }

                _vm.ImagePath = path;
                if (txtImagePath != null)
                {
                    txtImagePath.Text = path;
                }

                if (lblImageSize != null)
                {
                    lblImageSize.Text = _vm.ImageSizeText;
                }

                RefreshChrome();
            };
            picker.Controls.Add(txtImagePath);
            picker.Controls.Add(browse);
            picker.Controls.Add(demo);
            table.Controls.Add(picker, 1, table.RowCount - 1);

            AddRow(table, "图像尺寸");
            lblImageSize = MakeValueLabel(_vm.ImageSizeText);
            table.Controls.Add(lblImageSize, 1, table.RowCount - 1);

            AddRow(table, string.Empty);
            table.Controls.Add(MakeHint("这一步只是把图像接到流程的起点；工具的检测区域会在下一步单独指定。"), 1, table.RowCount - 1);
        }

        private void BuildToolStep(TableLayoutPanel table)
        {
            AddRow(table, "检测工具");
            cboTool = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 0, 6)
            };
            foreach (FlowNodeType type in ApplicationWizardViewModel.ToolOptions)
            {
                cboTool.Items.Add(FlowCatalog.GetTitle(type) + " — " + FlowCatalog.GetDescription(type));
            }

            cboTool.SelectedIndex = Array.IndexOf(ApplicationWizardViewModel.ToolOptions, _vm.ToolType);
            if (cboTool.SelectedIndex < 0)
            {
                cboTool.SelectedIndex = 0;
            }

            cboTool.SelectedIndexChanged += (s, e) =>
            {
                if (cboTool.SelectedIndex >= 0)
                {
                    _vm.ToolType = ApplicationWizardViewModel.ToolOptions[cboTool.SelectedIndex];
                }
            };
            table.Controls.Add(cboTool, 1, table.RowCount - 1);

            AddRow(table, "端子");
            table.Controls.Add(MakeValueLabel(_vm.ToolTerminalsText, 44), 1, table.RowCount - 1);

            AddRow(table, "检测区域");
            FlowLayoutPanel roiPanel = new FlowLayoutPanel
            {
                AutoSize = true,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 4)
            };
            chkUseRoi = new CheckBox
            {
                Text = "只看框内区域",
                Checked = _vm.UseRoi,
                AutoSize = true,
                Margin = new Padding(0, 4, 8, 0)
            };
            chkUseRoi.CheckedChanged += (s, e) => _vm.UseRoi = chkUseRoi.Checked;
            roiPanel.Controls.Add(chkUseRoi);

            numRoiX = MakeNumeric(_vm.RoiX, 0, 10000, 0);
            numRoiY = MakeNumeric(_vm.RoiY, 0, 10000, 0);
            numRoiW = MakeNumeric(_vm.RoiWidth, 2, 10000, 0);
            numRoiH = MakeNumeric(_vm.RoiHeight, 2, 10000, 0);
            numRoiX.ValueChanged += (s, e) => _vm.RoiX = (int)numRoiX.Value;
            numRoiY.ValueChanged += (s, e) => _vm.RoiY = (int)numRoiY.Value;
            numRoiW.ValueChanged += (s, e) => _vm.RoiWidth = (int)numRoiW.Value;
            numRoiH.ValueChanged += (s, e) => _vm.RoiHeight = (int)numRoiH.Value;

            roiPanel.Controls.Add(MakeInlineLabel("X"));
            roiPanel.Controls.Add(numRoiX);
            roiPanel.Controls.Add(MakeInlineLabel("Y"));
            roiPanel.Controls.Add(numRoiY);
            roiPanel.Controls.Add(MakeInlineLabel("宽"));
            roiPanel.Controls.Add(numRoiW);
            roiPanel.Controls.Add(MakeInlineLabel("高"));
            roiPanel.Controls.Add(numRoiH);
            table.Controls.Add(roiPanel, 1, table.RowCount - 1);

            AddRow(table, "区域摘要");
            table.Controls.Add(MakeValueLabel(_vm.RoiText), 1, table.RowCount - 1);
        }

        private void BuildParameterStep(TableLayoutPanel table)
        {
            if (_vm.Parameters.Count == 0)
            {
                AddRow(table, "参数");
                table.Controls.Add(MakeValueLabel("该工具没有可调参数。"), 1, table.RowCount - 1);
                return;
            }

            foreach (WizardParameterItem item in _vm.Parameters)
            {
                AddRow(table, item.Label + (string.IsNullOrWhiteSpace(item.Unit) ? string.Empty : "（" + item.Unit + "）"));
                if (item.Kind == NodeParameterKind.Bool)
                {
                    CheckBox check = new CheckBox
                    {
                        Text = "启用",
                        Checked = item.Flag,
                        AutoSize = true,
                        Margin = new Padding(0, 4, 0, 4)
                    };
                    WizardParameterItem captured = item;
                    check.CheckedChanged += (s, e) => captured.Flag = check.Checked;
                    table.Controls.Add(check, 1, table.RowCount - 1);
                }
                else
                {
                    NumericUpDown number = MakeNumeric((decimal)item.NumberValue,
                        (decimal)item.Spec.Min, (decimal)item.Spec.Max, item.Spec.Decimals);
                    WizardParameterItem captured = item;
                    number.ValueChanged += (s, e) =>
                    {
                        captured.Text = number.Value.ToString("F" + Math.Max(0, captured.Spec.Decimals));
                    };
                    table.Controls.Add(number, 1, table.RowCount - 1);
                }
            }

            AddRow(table, string.Empty);
            table.Controls.Add(MakeHint("这些值会原样写进生成的工具节点；生成后仍可在“视觉工作台”里继续微调。"), 1, table.RowCount - 1);
        }

        private void BuildRuleStep(TableLayoutPanel table)
        {
            AddRow(table, "判定指标");
            cboMetric = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 0, 6)
            };
            cboMetric.Items.AddRange(_vm.MetricLabels);
            cboMetric.SelectedIndex = Math.Max(0, Array.IndexOf(_vm.MetricLabels, _vm.SelectedMetricLabel));
            cboMetric.SelectedIndexChanged += (s, e) =>
            {
                if (cboMetric.SelectedIndex >= 0)
                {
                    _vm.SelectedMetricLabel = _vm.MetricLabels[cboMetric.SelectedIndex];
                    if (lblRule != null)
                    {
                        lblRule.Text = _vm.RuleText;
                    }
                }
            };
            table.Controls.Add(cboMetric, 1, table.RowCount - 1);

            AddRow(table, "运算符");
            cboOperator = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(0, 2, 0, 6)
            };
            cboOperator.Items.AddRange(_vm.OperatorOptions);
            cboOperator.SelectedIndex = Math.Max(0, Array.IndexOf(_vm.OperatorOptions, _vm.SelectedOperator));
            cboOperator.SelectedIndexChanged += (s, e) =>
            {
                if (cboOperator.SelectedIndex >= 0)
                {
                    _vm.SelectedOperator = _vm.OperatorOptions[cboOperator.SelectedIndex];
                    if (lblRule != null)
                    {
                        lblRule.Text = _vm.RuleText;
                    }
                }
            };
            table.Controls.Add(cboOperator, 1, table.RowCount - 1);

            AddRow(table, "阈值");
            numThreshold = MakeNumeric((decimal)_vm.Threshold, 0, 1000000, 3);
            numThreshold.ValueChanged += (s, e) =>
            {
                _vm.Threshold = (double)numThreshold.Value;
                if (lblRule != null)
                {
                    lblRule.Text = _vm.RuleText;
                }
            };
            table.Controls.Add(numThreshold, 1, table.RowCount - 1);

            AddRow(table, "规则");
            lblRule = MakeValueLabel(_vm.RuleText, 40);
            lblRule.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
            lblRule.ForeColor = Color.FromArgb(150, 60, 30);
            table.Controls.Add(lblRule, 1, table.RowCount - 1);
        }

        private void BuildOutputStep(TableLayoutPanel table)
        {
            AddRow(table, "应用名称");
            txtProjectName = new TextBox { Dock = DockStyle.Fill, Text = _vm.ProjectName, Margin = new Padding(0, 2, 0, 6) };
            txtProjectName.TextChanged += (s, e) => _vm.ProjectName = txtProjectName.Text;
            table.Controls.Add(txtProjectName, 1, table.RowCount - 1);

            AddRow(table, "工程编码");
            txtProjectCode = new TextBox { Dock = DockStyle.Fill, Text = _vm.ProjectCode, Margin = new Padding(0, 2, 0, 6) };
            txtProjectCode.TextChanged += (s, e) => _vm.ProjectCode = txtProjectCode.Text;
            table.Controls.Add(txtProjectCode, 1, table.RowCount - 1);

            AddRow(table, "Job 名称");
            table.Controls.Add(MakeValueLabel(_vm.JobName + "（自动生成，随工程保存）"), 1, table.RowCount - 1);

            AddRow(table, "检测记录");
            chkAutoRecord = new CheckBox
            {
                Text = "每次判定后自动追加一条运行记录",
                Checked = _vm.AutoAppendRecord,
                AutoSize = true,
                Margin = new Padding(0, 4, 0, 4)
            };
            chkAutoRecord.CheckedChanged += (s, e) => _vm.AutoAppendRecord = chkAutoRecord.Checked;
            table.Controls.Add(chkAutoRecord, 1, table.RowCount - 1);

            AddRow(table, "保存位置");
            table.Controls.Add(MakeValueLabel(AppPaths.DefaultProjectDirectory + "\\{工程名称}" + AppPaths.ProjectExtension), 1, table.RowCount - 1);
        }

        private void BuildFinishStep(TableLayoutPanel table)
        {
            AddRow(table, "摘要");
            lblSummary = MakeValueLabel(_vm.BuildSummaryText(), 150);
            table.Controls.Add(lblSummary, 1, table.RowCount - 1);

            AddRow(table, "结果");
            table.Controls.Add(MakeValueLabel(string.IsNullOrWhiteSpace(_vm.GeneratedPath)
                ? "还没生成。点右下角“生成并打开”创建工程。"
                : "已生成：" + _vm.GeneratedPath), 1, table.RowCount - 1);

            AddRow(table, string.Empty);
            FlowLayoutPanel actions = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            Button openWorkbench = new Button { Text = "打开视觉工作台", Width = 130, Height = 28, Margin = new Padding(0, 4, 8, 0) };
            openWorkbench.Click += (s, e) => AppServices.Navigation.Navigate(PageKeys.Workbench);
            actions.Controls.Add(openWorkbench);
            table.Controls.Add(actions, 1, table.RowCount - 1);
        }

        #endregion

        #region 表单小工具

        private static void AddRow(TableLayoutPanel table, string caption)
        {
            int row = table.RowCount++;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            Label label = new Label
            {
                Text = caption,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Height = 26,
                Margin = new Padding(0, 4, 8, 4),
                Font = new Font("Microsoft YaHei UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(70, 74, 84),
                TextAlign = ContentAlignment.TopRight
            };
            table.Controls.Add(label, 0, row);
        }

        private static Label MakeValueLabel(string text, int height = 26)
        {
            return new Label
            {
                Text = text ?? string.Empty,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Height = height,
                Margin = new Padding(0, 4, 0, 4),
                Font = new Font("Microsoft YaHei UI", 8.5F),
                ForeColor = Color.FromArgb(45, 48, 55)
            };
        }

        private static Label MakeHint(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Height = 34,
                Margin = new Padding(0, 4, 0, 4),
                Font = new Font("Microsoft YaHei UI", 8F),
                ForeColor = Color.Gray
            };
        }

        private static Label MakeInlineLabel(string text)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Margin = new Padding(6, 6, 0, 0),
                Font = new Font("Microsoft YaHei UI", 8.5F),
                ForeColor = Color.DimGray
            };
        }

        private static NumericUpDown MakeNumeric(decimal value, decimal min, decimal max, int decimals)
        {
            return new NumericUpDown
            {
                Width = 90,
                Minimum = min,
                Maximum = max,
                DecimalPlaces = Math.Max(0, decimals),
                Increment = decimals > 0 ? 0.1M : 1M,
                Value = Math.Min(max, Math.Max(min, value)),
                Margin = new Padding(2, 2, 2, 2)
            };
        }

        #endregion

        private void Generate()
        {
            string path = _vm.Generate();
            if (string.IsNullOrWhiteSpace(path))
            {
                RefreshChrome();
                return;
            }

            ShowStep(_vm.CurrentStep);
            RefreshChrome();
        }

        /// <summary>供自动化测试：切到指定步骤（只能逐级前进）。</summary>
        public void AdvanceToStepForTest(int target)
        {
            while (_vm.CurrentStep < target && _vm.GoNext())
            {
            }

            ShowStep(_vm.CurrentStep);
            RefreshChrome();
        }

        /// <summary>供自动化测试：直接设图像并前进到工具步骤。</summary>
        public void SetImageForTest(string path)
        {
            _vm.ImagePath = path;
            RefreshChrome();
            ShowStep(_vm.CurrentStep);
        }
    }
}
