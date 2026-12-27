using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using VisionDemo1.Common;
using VisionDemo1.Models;
using VisionDemo1.ViewModels;
using VisionDemo1.Views.Controls;

namespace VisionDemo1.Views.Pages
{
    /// <summary>
    /// 视觉工作台（三栏页面）：
    /// 左 = 视觉工具箱（上）+ 选中工具属性（下，参数随节点自动生成）；
    /// 中 = 流程画布（拖入工具、连线、运行成功绿色 / 失败红色）；
    /// 右 = 图像显示（右键菜单：适应窗口 / 像素 / 拖动 / 编辑）。
    /// View 只负责交互与渲染，数据与算法由 FlowDesignViewModel + BLL 提供。
    /// </summary>
    public partial class VisionWorkbenchUC : UserControl
    {
        private readonly FlowDesignViewModel _vm;
        private string _structureSignature = string.Empty;
        private Point _dragStart = Point.Empty;
        private bool _syncing;
        private Panel imageViewHost;
        private Button btnTabResult;
        private Button btnTabSource;
        private Label lblImageOwner;
        private int _imageTabIndex;
        private ImageViewer imageViewerSource;
        private Bitmap _sourceCopy;

        // Job 状态栏（QuickBuild 风格：Job 名 / 运行模式 / 判定 / PASS·FAIL 计数 / 输出值）
        private Panel panelJob;
        private TextBox txtJobName;
        private ComboBox cboRunMode;
        private Label lblJobVerdict;
        private Label lblJobStats;
        private Label lblJobDetail;
        private ListView listJobOutputs;
        private Timer jobTimer;
        private bool _continuousRunning;

        public VisionWorkbenchUC()
        {
            InitializeComponent();
            BuildImageTabs();
            _vm = new FlowDesignViewModel();

            InitPalette();
            BuildJobBar();
            BindEvents();

            flowCanvas.Flow = _vm.Flow;
            _structureSignature = ComputeSignature(_vm.Flow);
            RebuildPropertyPanel();
            UpdateSummary();
            UpdateJobBar();
            lblStatus.Text = _vm.StatusText;
            if (_vm.PreviewImage != null)
            {
                imageViewer.SetImage(_vm.PreviewImage);
            }

            UpdateSourceView();
        }

        /// <summary>供自动化测试 / 外部驱动使用的 ViewModel。</summary>
        public FlowDesignViewModel ViewModel
        {
            get { return _vm; }
        }

        /// <summary>中间的流程画布（供测试校验拖放接收与节点添加）。</summary>
        public VisionDemo1.Views.Controls.FlowCanvas Canvas
        {
            get { return flowCanvas; }
        }

        /// <summary>供 uitest 使用：执行流程并返回状态文字。</summary>
        public string ExecuteFlowForTest()
        {
            RunFlow();
            return _vm.StatusText;
        }

        /// <summary>供 uitest 使用：选中指定类型的第一个节点（同步刷新属性面板与结果图）。</summary>
        public bool SelectNodeForTest(FlowNodeType type)
        {
            if (_vm.Flow == null)
            {
                return false;
            }

            FlowNode node = _vm.Flow.Nodes.Find(n => n.Type == type);
            if (node == null)
            {
                return false;
            }

            flowCanvas.SelectNode(node.Id);
            return true;
        }

        /// <summary>供 uitest 使用：切换右侧图像页签（0 = 分析结果图，1 = 原图）。</summary>
        public void SelectImageTabForTest(int index)
        {
            ApplyImageTab(index);
            Application.DoEvents();
            imageViewHost.Refresh();
            Application.DoEvents();
            System.Threading.Thread.Sleep(120);
            Application.DoEvents();
        }

        /// <summary>供 uitest 使用：当前图像区标题栏文字（用来确认显示的是哪个工具的分析图）。</summary>
        public string ImageTitleForTest
        {
            get
            {
                if (lblImageOwner != null && !string.IsNullOrWhiteSpace(lblImageOwner.Text))
                {
                    return lblImageOwner.Text;
                }

                return lblImageTitle == null ? string.Empty : lblImageTitle.Text;
            }
        }

        /// <summary>右侧图像页签数量（固定 2：分析结果 / 原图）。</summary>
        public int ImageTabCount
        {
            get { return 2; }
        }

        /// <summary>当前显示的图像页签（0 = 分析结果，1 = 原图）。</summary>
        public int CurrentImageTab
        {
            get { return _imageTabIndex; }
        }

        /// <summary>“原图”页签是否已有图像。</summary>
        public bool SourceTabHasImage
        {
            get { return imageViewerSource != null && imageViewerSource.HasImage; }
        }

        /// <summary>测试用：结果图窗口的右键菜单项。</summary>
        public string[] ResultViewerMenuTexts
        {
            get { return imageViewer == null ? new string[0] : imageViewer.ContextMenuTexts; }
        }

        /// <summary>测试用：原图窗口的右键菜单项（两个图像窗口菜单应完全一致）。</summary>
        public string[] SourceViewerMenuTexts
        {
            get { return imageViewerSource == null ? new string[0] : imageViewerSource.ContextMenuTexts; }
        }

        /// <summary>测试用：在当前显示的图像窗口中央弹出右键菜单。</summary>
        public void ShowImageMenuForTest()
        {
            ImageViewer viewer = _imageTabIndex == 1 ? imageViewerSource : imageViewer;
            if (viewer == null || viewer.ClientSize.Width <= 0)
            {
                return;
            }

            viewer.ShowContextMenu(new Point(viewer.ClientSize.Width / 2, viewer.ClientSize.Height / 2));
        }

        /// <summary>测试用：收起图像窗口的右键菜单。</summary>
        public void CloseImageMenuForTest()
        {
            if (imageViewer != null)
            {
                imageViewer.CloseContextMenu();
            }

            if (imageViewerSource != null)
            {
                imageViewerSource.CloseContextMenu();
            }
        }

        /// <summary>测试用：当前显示的图像窗口右键菜单是否弹出。</summary>
        public bool CurrentImageMenuVisible
        {
            get
            {
                ImageViewer viewer = _imageTabIndex == 1 ? imageViewerSource : imageViewer;
                return viewer != null && viewer.IsContextMenuVisible;
            }
        }

        #region 初始化与事件绑定

        /// <summary>
        /// 右侧图像区改成双页签（自绘按钮页签）：页签 1 = 视觉工具分析后的结果图，页签 2 = 流程输入原图。
        /// 两个页签都用 ImageViewer，右键菜单（适应窗口 / 像素 / 拖动 / 编辑）完全一致。
        /// </summary>
        private void BuildImageTabs()
        {
            panelImageHost.SuspendLayout();
            panelImageHost.Controls.Remove(imageViewer);

            Panel tabBar = new Panel();
            tabBar.Dock = DockStyle.Top;
            tabBar.Height = 28;

            btnTabResult = MakeImageTab("分析结果图", 0, 0);
            btnTabSource = MakeImageTab("原图", 1, 104);

            // 页签右侧显示“当前看的是哪个工具的分析图”，点哪个工具就跟着变
            lblImageOwner = new Label();
            lblImageOwner.AutoSize = false;
            lblImageOwner.Dock = DockStyle.Right;
            lblImageOwner.Width = 300;
            lblImageOwner.Padding = new Padding(0, 0, 10, 0);
            lblImageOwner.TextAlign = ContentAlignment.MiddleRight;
            lblImageOwner.BackColor = Color.White;
            lblImageOwner.ForeColor = Color.FromArgb(88, 96, 108);
            lblImageOwner.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);

            tabBar.Controls.Add(lblImageOwner);
            tabBar.Controls.Add(btnTabSource);
            tabBar.Controls.Add(btnTabResult);

            imageViewerSource = new ImageViewer();
            imageViewerSource.Dock = DockStyle.Fill;
            imageViewerSource.BackColor = Color.FromArgb(38, 40, 44);
            imageViewerSource.Visible = false;

            imageViewer.Dock = DockStyle.Fill;
            imageViewHost = new Panel();
            imageViewHost.Dock = DockStyle.Fill;
            imageViewHost.BackColor = Color.FromArgb(38, 40, 44);
            imageViewHost.Controls.Add(imageViewerSource);
            imageViewHost.Controls.Add(imageViewer);

            // Fill 先加、Top 后加，保证页签条在图像上方
            panelImageHost.Controls.Add(imageViewHost);
            panelImageHost.Controls.Add(tabBar);
            panelImageHost.ResumeLayout(true);

            imageViewerSource.PixelInfo += text => lblPixel.Text = "原图像素：" + text;
            imageViewerSource.ZoomChanged += text => lblZoom.Text = text;
            imageViewerSource.SaveRequested += SaveViewerImage;

            ApplyImageTab(0);
        }

        private Button MakeImageTab(string text, int index, int x)
        {
            Button button = new Button();
            button.Text = text;
            button.Location = new Point(x, 2);
            button.Size = new Size(100, 24);
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = Color.FromArgb(180, 186, 196);
            button.Font = new Font("Microsoft YaHei UI", 9F);
            button.Tag = index;
            button.Click += (s, e) => ApplyImageTab(index);
            return button;
        }

        /// <summary>页签右侧的归属提示：明确写出“当前看的是哪个工具的分析图”。</summary>
        private void RefreshImageOwnerLabel()
        {
            if (lblImageOwner == null)
            {
                return;
            }

            if (_imageTabIndex == 1)
            {
                lblImageOwner.Text = "原图：流程输入";
                return;
            }

            string owner = _vm == null ? null : _vm.PreviewOwnerText;
            lblImageOwner.Text = string.IsNullOrWhiteSpace(owner) ? "分析图：—" : "分析图：" + owner;
        }

        /// <summary>图像区标题：结果页显示“分析结果 · 当前是哪个工具的分析图”，原图页显示输入图。</summary>
        private string BuildImageTitle()
        {
            if (_imageTabIndex == 1)
            {
                return "原图（右键：适应窗口 / 像素 / 拖动 / 移动 / 编辑）";
            }

            string owner = _vm == null ? null : _vm.PreviewOwnerText;
            return string.IsNullOrWhiteSpace(owner)
                ? "分析结果（右键：适应窗口 / 像素 / 拖动 / 移动 / 编辑）"
                : "分析结果 · " + owner + "（右键：适应窗口 / 像素 / 拖动 / 编辑）";
        }

        /// <summary>切换图像页签：0 = 结果图，1 = 原图（只显示其中一个 ImageViewer）。</summary>
        private void ApplyImageTab(int index)
        {
            if (imageViewerSource == null || btnTabResult == null)
            {
                return;
            }

            bool source = index == 1;
            _imageTabIndex = source ? 1 : 0;
            imageViewer.Visible = !source;
            imageViewerSource.Visible = source;

            btnTabResult.BackColor = source ? Color.FromArgb(228, 231, 236) : Color.White;
            btnTabSource.BackColor = source ? Color.White : Color.FromArgb(228, 231, 236);
            btnTabResult.Font = new Font("Microsoft YaHei UI", 9F, source ? FontStyle.Regular : FontStyle.Bold);
            btnTabSource.Font = new Font("Microsoft YaHei UI", 9F, source ? FontStyle.Bold : FontStyle.Regular);

            lblImageTitle.Text = BuildImageTitle();
            RefreshImageOwnerLabel();
            lblPixel.Text = "像素：—";

            if (source)
            {
                UpdateSourceView();
                if (imageViewerSource.HasImage)
                {
                    imageViewerSource.FitToWindow();
                }

                imageViewerSource.BringToFront();
                imageViewerSource.Refresh();
            }
            else
            {
                if (imageViewer.HasImage)
                {
                    imageViewer.FitToWindow();
                }

                imageViewer.BringToFront();
                imageViewer.Refresh();
            }
        }

        /// <summary>把流程输入原图（图像源自选图像优先，否则工程图像）刷到“原图”页签。</summary>
        private void UpdateSourceView()
        {
            if (imageViewerSource == null)
            {
                return;
            }

            Bitmap source = _vm.SourcePreviewImage;
            imageViewerSource.ClearImage();
            if (_sourceCopy != null)
            {
                _sourceCopy.Dispose();
                _sourceCopy = null;
            }

            if (source == null)
            {
                return;
            }

            // 复制一份，避免与 VM 持有的位图共享生命周期（VM 切工程时会释放它）
            _sourceCopy = new Bitmap(source);
            imageViewerSource.SetImage(_sourceCopy);
        }

        /// <summary>连线工具按钮的两种状态（灰色常规 / 橙色连线中）。</summary>
        private void UpdateConnectButton()
        {
            bool on = flowCanvas.ConnectMode;
            btnConnect.Text = on ? "连线中…" : "连线工具";
            btnConnect.BackColor = on ? Color.FromArgb(230, 120, 20) : SystemColors.Control;
            btnConnect.ForeColor = on ? Color.White : SystemColors.ControlText;
        }

        #endregion

        #region Job 状态栏（QuickBuild 的 Job 面板）

        /// <summary>
        /// 在画布下方挂一条 Job 状态栏：Job 名称、运行模式、判定、PASS/FAIL 与合格率、输出值列表。
        /// 对应 VisionPro QuickBuild 里“Job 状态 + Result 面板”的位置。
        /// </summary>
        private void BuildJobBar()
        {
            panelJob = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 162,
                BackColor = Color.FromArgb(247, 248, 250),
                Padding = new Padding(6, 4, 6, 4)
            };

            Panel top = new Panel { Dock = DockStyle.Top, Height = 30, BackColor = Color.Transparent };
            Label tag = new Label
            {
                Text = "Job：",
                AutoSize = true,
                Location = new Point(2, 7),
                Font = new Font("微软雅黑", 9F, FontStyle.Bold)
            };
            txtJobName = new TextBox
            {
                Location = new Point(46, 4),
                Width = 120,
                Font = new Font("微软雅黑", 9F)
            };
            Label modeTag = new Label
            {
                Text = "运行模式：",
                AutoSize = true,
                Location = new Point(176, 7),
                Font = new Font("微软雅黑", 9F)
            };
            cboRunMode = new ComboBox
            {
                Location = new Point(252, 3),
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("微软雅黑", 9F)
            };
            cboRunMode.Items.AddRange(new object[] { "单次运行", "连续运行" });

            Button btnResetJob = new Button
            {
                Text = "统计清零",
                Location = new Point(364, 2),
                Size = new Size(78, 26),
                FlatStyle = FlatStyle.System,
                Font = new Font("微软雅黑", 8.5F)
            };
            Button btnExport = new Button
            {
                Text = "导出报告",
                Location = new Point(448, 2),
                Size = new Size(78, 26),
                FlatStyle = FlatStyle.System,
                Font = new Font("微软雅黑", 8.5F)
            };
            lblJobStats = new Label
            {
                AutoSize = false,
                Location = new Point(536, 7),
                Size = new Size(260, 18),
                Font = new Font("微软雅黑", 8.5F),
                ForeColor = Color.FromArgb(70, 70, 70),
                Text = "PASS 0 / FAIL 0 ｜ 合格率 0.0%"
            };
            lblJobVerdict = new Label
            {
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(806, 2),
                Size = new Size(120, 24),
                Font = new Font("微软雅黑", 12F, FontStyle.Bold),
                ForeColor = Color.DimGray,
                Text = "未运行"
            };
            lblJobDetail = new Label
            {
                AutoSize = false,
                Location = new Point(6, 32),
                Size = new Size(300, 16),
                Font = new Font("微软雅黑", 8F),
                ForeColor = Color.Gray,
                Text = "运行 Job 后这里显示判定依据与输出值。"
            };

            top.Controls.Add(tag);
            top.Controls.Add(txtJobName);
            top.Controls.Add(modeTag);
            top.Controls.Add(cboRunMode);
            top.Controls.Add(btnResetJob);
            top.Controls.Add(btnExport);
            top.Controls.Add(lblJobStats);
            top.Controls.Add(lblJobVerdict);

            listJobOutputs = new ListView
            {
                Dock = DockStyle.Fill,
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                HeaderStyle = ColumnHeaderStyle.Nonclickable,
                Font = new Font("微软雅黑", 8.5F),
                BackColor = Color.White
            };
            listJobOutputs.Columns.Add("指标", 150);
            listJobOutputs.Columns.Add("数值", 90, HorizontalAlignment.Right);
            listJobOutputs.Columns.Add("单位", 60);
            listJobOutputs.Columns.Add("来源工具", 120);
            listJobOutputs.Columns.Add("键", 130);

            panelJob.Controls.Add(listJobOutputs);
            panelJob.Controls.Add(lblJobDetail);
            panelJob.Controls.Add(top);
            splitRight.Panel1.Controls.Add(panelJob);
            splitRight.Panel1.Controls.SetChildIndex(panelJob, 0);

            jobTimer = new Timer { Interval = 900 };
            jobTimer.Tick += (s, e) =>
            {
                if (!_continuousRunning || _vm.IsBusy)
                {
                    return;
                }

                _vm.RunWholeProject();
            };

            txtJobName.Leave += (s, e) =>
            {
                if (_syncing)
                {
                    return;
                }

                if (_vm.JobName != txtJobName.Text)
                {
                    _vm.SetJobName(txtJobName.Text);
                    UpdateJobBar();
                }
            };
            txtJobName.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    if (!_syncing)
                    {
                        _vm.SetJobName(txtJobName.Text);
                        UpdateJobBar();
                    }

                    flowCanvas.Focus();
                }
            };
            cboRunMode.SelectedIndexChanged += (s, e) =>
            {
                if (_syncing)
                {
                    return;
                }

                JobRunMode mode = cboRunMode.SelectedIndex == 1 ? JobRunMode.Continuous : JobRunMode.Single;
                _vm.SetRunMode(mode);
                ApplyRunMode(mode);
                UpdateJobBar();
            };
            btnResetJob.Click += (s, e) =>
            {
                StopContinuous("已停止连续运行。");
                _vm.ResetJobCommand.Execute(null);
                UpdateJobBar();
            };
            btnExport.Click += (s, e) =>
            {
                StopContinuous(null);
                _vm.ExportJobCommand.Execute(null);
            };
            this.Disposed += (s, e) =>
            {
                if (jobTimer != null)
                {
                    jobTimer.Stop();
                    jobTimer.Dispose();
                    jobTimer = null;
                }
            };
        }

        /// <summary>按运行模式启停连续执行（连续模式下由计时器反复跑整个工程）。</summary>
        private void ApplyRunMode(JobRunMode mode)
        {
            if (mode == JobRunMode.Continuous)
            {
                if (_vm.Flow == null || _vm.Flow.Nodes.Count == 0)
                {
                    lblStatus.Text = "连续运行需要画布上至少有一个节点。";
                    return;
                }

                _continuousRunning = true;
                if (jobTimer != null)
                {
                    jobTimer.Start();
                }

                lblStatus.Text = "Job 连续运行中（每 0.9 s 执行一次整个工程），切回“单次运行”即停止。";
            }
            else
            {
                StopContinuous(null);
            }
        }

        private void StopContinuous(string statusText)
        {
            _continuousRunning = false;
            if (jobTimer != null)
            {
                jobTimer.Stop();
            }

            if (!string.IsNullOrWhiteSpace(statusText))
            {
                lblStatus.Text = statusText;
            }
        }

        /// <summary>把 ViewModel 的 Job 状态刷到状态栏（判定颜色 / 计数 / 输出值列表）。</summary>
        private void UpdateJobBar()
        {
            if (panelJob == null)
            {
                return;
            }

            _syncing = true;
            try
            {
                if (txtJobName.Text != _vm.JobName)
                {
                    txtJobName.Text = _vm.JobName;
                }

                int index = _vm.RunMode == JobRunMode.Continuous ? 1 : 0;
                if (cboRunMode.SelectedIndex != index)
                {
                    cboRunMode.SelectedIndex = index;
                }
            }
            finally
            {
                _syncing = false;
            }

            lblJobVerdict.Text = _vm.JobVerdictText;
            lblJobVerdict.ForeColor = _vm.JobVerdict == JobVerdict.Pass
                ? Color.FromArgb(20, 140, 70)
                : (_vm.JobVerdict == JobVerdict.Fail ? Color.FromArgb(200, 50, 45) : Color.DimGray);
            lblJobStats.Text = _vm.JobStatisticsText;
            lblJobDetail.Text = _vm.JobVerdictDetail;

            listJobOutputs.BeginUpdate();
            try
            {
                listJobOutputs.Items.Clear();
                foreach (JobValue value in _vm.JobOutputs)
                {
                    ListViewItem item = new ListViewItem(value.Label);
                    item.SubItems.Add(value.ValueText);
                    item.SubItems.Add(value.Unit ?? string.Empty);
                    item.SubItems.Add(value.Source ?? string.Empty);
                    item.SubItems.Add(value.Key);
                    listJobOutputs.Items.Add(item);
                }
            }
            finally
            {
                listJobOutputs.EndUpdate();
            }
        }

        /// <summary>供自动化测试读取：Job 状态栏里的输出值行数。</summary>
        public int JobBarOutputCount
        {
            get { return listJobOutputs == null ? 0 : listJobOutputs.Items.Count; }
        }

        /// <summary>供自动化测试读取：Job 状态栏的判定文字。</summary>
        public string JobBarVerdictText
        {
            get { return lblJobVerdict == null ? string.Empty : lblJobVerdict.Text; }
        }

        /// <summary>供自动化测试读取：Job 运行模式下拉项。</summary>
        public string[] JobRunModeOptions
        {
            get
            {
                if (cboRunMode == null)
                {
                    return new string[0];
                }

                List<string> items = new List<string>();
                foreach (object item in cboRunMode.Items)
                {
                    items.Add(item == null ? string.Empty : item.ToString());
                }

                return items.ToArray();
            }
        }

        /// <summary>供自动化测试：切换运行模式（0 单次 / 1 连续），与用户下拉选择同一路径。</summary>
        public void SelectJobRunModeForTest(int index)
        {
            if (cboRunMode != null && index >= 0 && index < cboRunMode.Items.Count)
            {
                cboRunMode.SelectedIndex = index;
            }
        }

        /// <summary>供自动化测试：直接点一次 Job（不依赖按钮坐标）。</summary>
        public void RunJobForTest()
        {
            _vm.RunWholeProject();
            UpdateJobBar();
            UpdateSummary();
        }

        #endregion

        #region 工具树（左侧工具箱）

        /// <summary>工具箱里“分组标题”的占位项（不是可拖拽的工具）。</summary>
        private sealed class PaletteHeader
        {
            public PaletteHeader(string title)
            {
                Title = title;
            }

            public string Title { get; private set; }

            public override string ToString()
            {
                return Title;
            }
        }

        private void BindEvents()
        {
            btnRun.Click += (s, e) => RunFlow();
            btnRunChain.Click += (s, e) => RunChain();
            btnRunTool.Click += (s, e) => RunTool();
            btnConnect.UseVisualStyleBackColor = false;
            btnConnect.Click += (s, e) =>
            {
                flowCanvas.SetConnectMode(!flowCanvas.ConnectMode);
                UpdateConnectButton();
                lblStatus.Text = flowCanvas.ConnectMode
                    ? "连线工具：点起点工具 → 点目标工具即可连线（Esc 退出）。"
                    : "连线工具已关闭：可从节点底部圆点向下拖线，或在节点上右键“连接到”。";
            };
            btnArrange.Click += (s, e) =>
            {
                flowCanvas.ArrangeVertical();
                UpdateSummary();
                lblStatus.Text = "已按执行顺序纵向排列节点。";
            };
            btnSave.Click += (s, e) => SaveProject();
            btnDemo.Click += (s, e) => LoadDemoFlow();
            btnClear.Click += (s, e) => ClearFlow();

            flowCanvas.FlowChanged += (s, e) => OnCanvasFlowChanged();
            flowCanvas.SelectionChanged += (s, e) =>
            {
                // SelectNode 会触发 SelectedTitle 变更，属性面板在 OnViewModelChanged 中统一重建
                _vm.SelectNode(flowCanvas.SelectedNode);

                // 点选工具后自动回到“分析结果图”，方便直接看该节点结果并编辑
                if (_imageTabIndex != 0)
                {
                    ApplyImageTab(0);
                }

                UpdateSummary();
            };
            flowCanvas.Notify += message =>
            {
                lblStatus.Text = message;
                UpdateSummary();
            };

            _vm.PropertyChanged += OnViewModelChanged;

            imageViewer.PixelInfo += text => lblPixel.Text = "像素：" + text;
            imageViewer.ZoomChanged += text => lblZoom.Text = text;
            imageViewer.SaveRequested += SaveViewerImage;
        }

        private void OnViewModelChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case "Flow":
                    flowCanvas.Flow = _vm.Flow;
                    _structureSignature = ComputeSignature(_vm.Flow);
                    RebuildPropertyPanel();
                    UpdateSummary();
                    UpdateSourceView();
                    break;
                case "FlowSummary":
                case "HasFlow":
                    UpdateSummary();
                    break;
                case "StatusText":
                    lblStatus.Text = _vm.StatusText;
                    break;
                case "PreviewImage":
                    imageViewer.SetImage(_vm.PreviewImage);
                    lblImageTitle.Text = BuildImageTitle();
                    RefreshImageOwnerLabel();
                    break;
                case "PreviewOwnerText":
                    lblImageTitle.Text = BuildImageTitle();
                    RefreshImageOwnerLabel();
                    break;
                case "SourcePreviewImage":
                    UpdateSourceView();
                    break;
                case "SelectedTitle":
                case "SelectedHint":
                    RebuildPropertyPanel();
                    break;
                case "SelectedStateText":
                case "SelectedResultText":
                case "SelectedFlowNeighbors":
                    UpdateStatusLabels();
                    break;
            }
        }

        private void OnCanvasFlowChanged()
        {
            string signature = ComputeSignature(_vm.Flow);
            _vm.NotifyFlowChanged();

            // 只有结构（节点 / 连线）真的变了才清空结果图，单纯拖动节点位置不影响已算出的结果
            if (signature != _structureSignature)
            {
                _structureSignature = signature;
                _vm.InvalidateResults();
                RebuildPropertyPanel();
            }

            UpdateSummary();
        }

        private void UpdateSummary()
        {
            lblSummary.Text = _vm.FlowSummary + (AppServices.Session.IsDirty ? " · 未保存" : string.Empty);
            UpdateJobBar();
        }

        private static string ComputeSignature(VisionFlow flow)
        {
            if (flow == null)
            {
                return string.Empty;
            }

            List<string> parts = new List<string>();
            foreach (FlowNode node in flow.Nodes)
            {
                parts.Add(node.Id + ":" + (int)node.Type);
            }

            parts.Add("|");
            foreach (FlowLink link in flow.Links)
            {
                parts.Add(link.FromId + ">" + link.ToId);
            }

            return string.Join(",", parts.ToArray());
        }

        #endregion

        #region 左侧：视觉工具箱

        private void InitPalette()
        {
            // QuickBuild 风格工具树：按“图像输入 / 检测工具 / 结果判定”分组，组标题不可拖动
            foreach (string groupId in FlowCatalog.GroupOrder)
            {
                bool hasChild = false;
                foreach (FlowNodeType candidate in FlowCatalog.AllTypes)
                {
                    hasChild |= FlowCatalog.GetDefaultGroupId(candidate) == groupId;
                }

                if (!hasChild)
                {
                    continue;
                }

                lstPalette.Items.Add(new PaletteHeader(JobGroupKeys.GetName(groupId)));
                foreach (FlowNodeType type in FlowCatalog.AllTypes)
                {
                    if (FlowCatalog.GetDefaultGroupId(type) == groupId)
                    {
                        lstPalette.Items.Add(type);
                    }
                }
            }

            lstPalette.DrawMode = DrawMode.OwnerDrawVariable;
            lstPalette.MeasureItem += (s, e) =>
            {
                if (e.Index < 0 || e.Index >= lstPalette.Items.Count)
                {
                    e.ItemHeight = 44;
                    return;
                }

                e.ItemHeight = lstPalette.Items[e.Index] is PaletteHeader ? 28 : 44;
            };
            lstPalette.DrawItem += DrawPaletteItem;
            lstPalette.MouseDown += (s, e) =>
            {
                int index = lstPalette.IndexFromPoint(e.Location);
                if (index < 0)
                {
                    _dragStart = Point.Empty;
                    return;
                }

                if (lstPalette.Items[index] is PaletteHeader)
                {
                    // 组标题不参与选择与拖拽
                    lstPalette.ClearSelected();
                    _dragStart = Point.Empty;
                    return;
                }

                lstPalette.SelectedIndex = index;
                _dragStart = e.Location;
            };
            lstPalette.MouseMove += (s, e) =>
            {
                if (e.Button != MouseButtons.Left || _dragStart == Point.Empty)
                {
                    return;
                }

                if (Math.Abs(e.X - _dragStart.X) < 6 && Math.Abs(e.Y - _dragStart.Y) < 6)
                {
                    return;
                }

                object item = lstPalette.SelectedItem;
                _dragStart = Point.Empty;
                if (item is FlowNodeType)
                {
                    BeginPaletteDrag((FlowNodeType)item);
                }
            };
            lstPalette.MouseUp += (s, e) => _dragStart = Point.Empty;

            // 双击工具箱条目：在画布可视区域中央偏层叠位置放一个节点（拖放的备用方式）
            lstPalette.MouseDoubleClick += (s, e) =>
            {
                int index = lstPalette.IndexFromPoint(e.Location);
                if (index < 0 || lstPalette.Items[index] is PaletteHeader)
                {
                    return;
                }

                FlowNodeType type = (FlowNodeType)lstPalette.Items[index];
                Point center = new Point(flowCanvas.ClientSize.Width / 2, flowCanvas.ClientSize.Height / 3);
                AddPaletteNode(type, center);
            };
        }

        /// <summary>工具箱里可拖拽的工具项数量（不含分组标题）。</summary>
        public int PaletteToolCount
        {
            get
            {
                int count = 0;
                foreach (object item in lstPalette.Items)
                {
                    if (item is FlowNodeType)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>工具箱分组标题数量（QuickBuild 工具树的分组）。</summary>
        public int PaletteGroupCount
        {
            get
            {
                int count = 0;
                foreach (object item in lstPalette.Items)
                {
                    if (item is PaletteHeader)
                    {
                        count++;
                    }
                }

                return count;
            }
        }

        /// <summary>取工具箱里的分组标题文本（顺序与界面一致）。</summary>
        public string[] PaletteGroupTitles
        {
            get
            {
                List<string> titles = new List<string>();
                foreach (object item in lstPalette.Items)
                {
                    PaletteHeader header = item as PaletteHeader;
                    if (header != null)
                    {
                        titles.Add(header.Title);
                    }
                }

                return titles.ToArray();
            }
        }

        /// <summary>
        /// 从工具箱拖出一个工具。DataObject 同时写入“类型格式”和“名称格式”，
        /// 画布端任一匹配即可接收，避免拖放因数据格式不一致被丢弃。
        /// </summary>
        private void BeginPaletteDrag(FlowNodeType type)
        {
            DataObject data = new DataObject();
            data.SetData(typeof(FlowNodeType), type);
            data.SetData(VisionDemo1.Views.Controls.FlowCanvas.NodeTypeFormat, type);

            DragDropEffects effect = lstPalette.DoDragDrop(data, DragDropEffects.Copy);

            lblStatus.Text = effect == DragDropEffects.Copy
                ? string.Format("已添加工具：{0}", FlowCatalog.GetTitle(type))
                : string.Format("未添加“{0}”：请把它拖到中间流程画布上。", FlowCatalog.GetTitle(type));
        }

        /// <summary>在画布指定客户区坐标添加节点，并同步选中与状态。</summary>
        private void AddPaletteNode(FlowNodeType type, Point clientPoint)
        {
            if (_vm.Flow == null)
            {
                AppServices.DialogService.ShowWarning("请先新建或打开一个工程，再添加工具。");
                return;
            }

            FlowNode node = flowCanvas.AddNodeAtClientPoint(type, clientPoint);
            if (node == null)
            {
                return;
            }

            flowCanvas.Invalidate();
            RebuildPropertyPanel();
            UpdateSummary();
        }

        private void DrawPaletteItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index < 0 || e.Index >= lstPalette.Items.Count)
            {
                return;
            }

            // 分组标题：浅灰底 + 加粗小字，形态与 QuickBuild 工具树的分组行一致
            PaletteHeader header = lstPalette.Items[e.Index] as PaletteHeader;
            if (header != null)
            {
                using (SolidBrush headerBack = new SolidBrush(Color.FromArgb(234, 237, 242)))
                {
                    e.Graphics.FillRectangle(headerBack, e.Bounds);
                }

                using (Font font = new Font("Microsoft YaHei UI", 8F, FontStyle.Bold))
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(90, 96, 108)))
                {
                    e.Graphics.DrawString(header.Title, font, brush,
                        new PointF(e.Bounds.X + 8, e.Bounds.Y + 6));
                }

                using (Pen line = new Pen(Color.FromArgb(214, 218, 226)))
                {
                    e.Graphics.DrawLine(line, e.Bounds.X + 8, e.Bounds.Bottom - 1, e.Bounds.Right - 8, e.Bounds.Bottom - 1);
                }

                return;
            }

            FlowNodeType type = (FlowNodeType)lstPalette.Items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            Color back = selected ? Color.FromArgb(219, 235, 252) : Color.White;
            using (SolidBrush brush = new SolidBrush(back))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }

            // 左侧功能色条：与画布节点头部颜色一致，便于对照
            using (SolidBrush accent = new SolidBrush(FlowCatalog.GetColor(type)))
            {
                e.Graphics.FillRectangle(accent, e.Bounds.X, e.Bounds.Y + 3, 5, e.Bounds.Height - 6);
            }

            using (Font titleFont = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold))
            using (SolidBrush titleBrush = new SolidBrush(Color.FromArgb(45, 48, 55)))
            {
                e.Graphics.DrawString(FlowCatalog.GetTitle(type), titleFont, titleBrush,
                    new PointF(e.Bounds.X + 14, e.Bounds.Y + 5));
            }

            using (Font descFont = new Font("Microsoft YaHei UI", 7.5F))
            using (SolidBrush descBrush = new SolidBrush(Color.Gray))
            {
                e.Graphics.DrawString(FlowCatalog.GetShortCode(type) + " · " + FlowCatalog.GetDescription(type),
                    descFont, descBrush, new RectangleF(e.Bounds.X + 14, e.Bounds.Y + 23, e.Bounds.Width - 18, 18));
            }

            using (Pen line = new Pen(Color.FromArgb(236, 238, 242)))
            {
                e.Graphics.DrawLine(line, e.Bounds.X, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            }
        }

        #endregion

        #region 左下：工具属性（按节点参数规格自动生成）

        private void RebuildPropertyPanel()
        {
            FlowNode node = _vm.SelectedNode;

            panelProps.SuspendLayout();
            foreach (Control control in new List<Control>(GetAllChildren(panelProps)))
            {
                control.Dispose();
            }

            panelProps.Controls.Clear();

            TableLayoutPanel table = new TableLayoutPanel
            {
                ColumnCount = 1,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Dock = DockStyle.Top,
                BackColor = Color.White,
                Padding = new Padding(8, 6, 8, 8)
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            panelProps.Controls.Add(table);

            int row = 0;
            AddCell(table, ref row, MakeLabel(_vm.SelectedTitle, 10.5F, FontStyle.Bold, Color.FromArgb(35, 38, 45), 24));

            // 框选多个工具时先给一行汇总，参数仍显示“主选工具”
            if (flowCanvas != null && flowCanvas.SelectedCount > 1)
            {
                AddCell(table, ref row, MakeLabel(
                    string.Format("已框选 {0} 个工具：下方参数属于主选工具“{1}”；右键可整理成一列/一行、对齐或批量删除。",
                        flowCanvas.SelectedCount, _vm.SelectedTitle),
                    8.5F, FontStyle.Regular, Color.FromArgb(190, 95, 20), 38));
            }

            if (node == null)
            {
                AddCell(table, ref row, MakeLabel("在中间画布点击一个工具节点：这里会显示它的参数、运行状态与结果文字；拖动参数即可实时改写流程。",
                    8.5F, FontStyle.Regular, Color.DimGray, 70));
                AddCell(table, ref row, MakeLabel("提示：从上到下连线——从节点底部圆点拖到下一个节点，或开启“连线工具”点选两端，或右键“连接到”；双击节点启用 / 停用；Delete 删除选中节点。",
                    8F, FontStyle.Regular, Color.Gray, 56));
            }
            else
            {
                AddCell(table, ref row, MakeLabel(_vm.SelectedHint, 8.5F, FontStyle.Regular, Color.DimGray, 34));

                // 工具在 Job 里的位置 + 端子（VisionPro：每个 Tool 的 Inputs / Outputs）
                Label groupLabel = MakeLabel(_vm.SelectedGroupText, 8F, FontStyle.Regular,
                    Color.FromArgb(30, 90, 150), 18);
                groupLabel.Name = "lblPropGroup";
                AddCell(table, ref row, groupLabel);

                Label terminalLabel = MakeLabel("端子  " + _vm.SelectedTerminalsText, 8F, FontStyle.Regular,
                    Color.Gray, 34);
                terminalLabel.Name = "lblPropTerminals";
                AddCell(table, ref row, terminalLabel);

                // 图像源：可直接选择流程使用的图像（随工程保存，执行时优先使用）
                if (node.Type == FlowNodeType.ImageSource)
                {
                    AddCell(table, ref row, MakeLabel("流程输入图像", 9F, FontStyle.Bold, Color.FromArgb(60, 64, 72), 22));
                    Label source = MakeLabel(_vm.SelectedSourceImageText, 8.5F, FontStyle.Regular,
                        Color.FromArgb(30, 90, 150), 34);
                    source.Name = "lblSourceImage";
                    AddCell(table, ref row, source);

                    FlowNode capturedSource = node;
                    AddCell(table, ref row, MakeButtonPair(
                        MakeButton("选择图像…", (s, e) => ChooseSourceImage(capturedSource)),
                        MakeButton("用工程图像", (s, e) => UseProjectImage(capturedSource))));
                }

                // 模板匹配：可指定模板图（随工程保存），不指定则用输入图像中央区域
                if (node.Type == FlowNodeType.Pattern)
                {
                    AddCell(table, ref row, MakeLabel("模板图像", 9F, FontStyle.Bold, Color.FromArgb(60, 64, 72), 22));
                    Label templateLabel = MakeLabel(_vm.SelectedTemplateText, 8.5F, FontStyle.Regular,
                        Color.FromArgb(30, 90, 150), 34);
                    templateLabel.Name = "lblTemplateImage";
                    AddCell(table, ref row, templateLabel);

                    FlowNode capturedPattern = node;
                    AddCell(table, ref row, MakeButtonPair(
                        MakeButton("选择模板…", (s, e) => ChooseTemplateImage(capturedPattern)),
                        MakeButton("用中央区域", (s, e) => UseCenterTemplate(capturedPattern))));
                }

                AddCell(table, ref row, MakeLabel("参数设置（单位 / 说明见标签）", 9F, FontStyle.Bold, Color.FromArgb(60, 64, 72), 22));

                foreach (NodeParameterSpec spec in FlowCatalog.GetParameterSpecs(node.Type))
                {
                    if (spec.Kind == NodeParameterKind.Number)
                    {
                        AddCell(table, ref row, MakeLabel(spec.Label + UnitText(spec), 8.5F, FontStyle.Regular, Color.FromArgb(55, 58, 65), 18));
                        AddCell(table, ref row, MakeNumericEditor(node, spec));
                    }
                    else if (spec.Kind == NodeParameterKind.Choice)
                    {
                        AddCell(table, ref row, MakeLabel(spec.Label, 8.5F, FontStyle.Regular, Color.FromArgb(55, 58, 65), 18));
                        AddCell(table, ref row, MakeChoiceEditor(node, spec));
                    }
                    else
                    {
                        AddCell(table, ref row, MakeCheckEditor(node, spec));
                    }
                }

                // 结果判定节点：把规则翻译成一句人话，避免只看下拉框猜含义
                if (node.Type == FlowNodeType.Result)
                {
                    JobRule rule = node.GetRule();
                    AddCell(table, ref row, MakeLabel("当前判定规则：" + (rule == null ? "未配置" : rule.Describe()),
                        8.5F, FontStyle.Bold, Color.FromArgb(150, 60, 30), 34));
                }

                AddCell(table, ref row, MakeLabel("运行状态", 9F, FontStyle.Bold, Color.FromArgb(60, 64, 72), 22));
                Label state = MakeLabel(_vm.SelectedStateText, 9F, FontStyle.Bold, StateColor(node.RunState), 20);
                state.Name = "lblPropState";
                AddCell(table, ref row, state);

                AddCell(table, ref row, MakeLabel("结果", 9F, FontStyle.Bold, Color.FromArgb(60, 64, 72), 22));
                Label result = MakeLabel(_vm.SelectedResultText, 8.5F, FontStyle.Regular, Color.FromArgb(45, 48, 55), 62);
                result.Name = "lblPropResult";
                result.BackColor = Color.FromArgb(248, 249, 251);
                result.Padding = new Padding(4, 2, 4, 2);
                AddCell(table, ref row, result);

                Label neighbors = MakeLabel("流程连线：" + _vm.SelectedFlowNeighbors, 8F, FontStyle.Regular, Color.DimGray, 34);
                neighbors.Name = "lblPropNeighbors";
                AddCell(table, ref row, neighbors);

                Button reset = new Button
                {
                    Text = "恢复该工具默认参数",
                    Height = 28,
                    Dock = DockStyle.Fill,
                    Margin = new Padding(0, 8, 0, 0)
                };
                FlowNode captured = node;
                reset.Click += (s, e) => ResetNodeParameters(captured);
                AddCell(table, ref row, reset);
            }

            panelProps.ResumeLayout();
        }

        private static IEnumerable<Control> GetAllChildren(Control root)
        {
            foreach (Control child in root.Controls)
            {
                yield return child;
                foreach (Control grand in GetAllChildren(child))
                {
                    yield return grand;
                }
            }
        }

        private static Label MakeLabel(string text, float size, FontStyle style, Color color, int height)
        {
            return new Label
            {
                Text = text ?? string.Empty,
                Font = new Font("Microsoft YaHei UI", size, style),
                ForeColor = color,
                AutoSize = false,
                Dock = DockStyle.Fill,
                Height = height,
                Margin = new Padding(0, 3, 0, 3)
            };
        }

        private static Button MakeButton(string text, EventHandler onClick)
        {
            Button button = new Button
            {
                Text = text,
                Height = 28,
                Dock = DockStyle.Fill,
                Margin = new Padding(2, 2, 2, 2)
            };
            button.Click += onClick;
            return button;
        }

        private static Control MakeButtonPair(Button left, Button right)
        {
            TableLayoutPanel pair = new TableLayoutPanel
            {
                ColumnCount = 2,
                RowCount = 1,
                Dock = DockStyle.Fill,
                Height = 32,
                Margin = new Padding(0, 0, 0, 4)
            };
            pair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
            pair.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
            pair.Controls.Add(left, 0, 0);
            pair.Controls.Add(right, 1, 0);
            return pair;
        }

        /// <summary>图像源节点：选择一张图像作为流程输入（写入节点 ImagePath，随工程保存）。</summary>
        private void ChooseSourceImage(FlowNode node)
        {
            if (node == null)
            {
                return;
            }

            string initial = null;
            try
            {
                if (!string.IsNullOrWhiteSpace(node.ImagePath))
                {
                    initial = Path.GetDirectoryName(node.ImagePath);
                }

                if (string.IsNullOrWhiteSpace(initial) && AppServices.Session.CurrentProject != null)
                {
                    string projectImage = AppServices.Session.CurrentProject.ImagePath;
                    if (!string.IsNullOrWhiteSpace(projectImage))
                    {
                        initial = Path.GetDirectoryName(projectImage);
                    }
                }
            }
            catch (ArgumentException)
            {
                initial = null;
            }

            if (string.IsNullOrWhiteSpace(initial) || !Directory.Exists(initial))
            {
                initial = AppPaths.DataDirectory;
            }

            string path = AppServices.DialogService.OpenFile("选择图像源使用的图像", AppPaths.ImageFilter, initial);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            _vm.SetSourceImage(node, path);
            RebuildPropertyPanel();
            flowCanvas.Invalidate();
            UpdateSummary();
        }

        /// <summary>模板匹配节点：选择一张模板图（写入 Texts[TemplatePath]，随工程保存）。</summary>
        private void ChooseTemplateImage(FlowNode node)
        {
            if (node == null)
            {
                return;
            }

            string initial = null;
            try
            {
                string current = node.GetText(FlowParamKeys.TemplatePath);
                if (!string.IsNullOrWhiteSpace(current))
                {
                    initial = Path.GetDirectoryName(current);
                }

                if (string.IsNullOrWhiteSpace(initial) && AppServices.Session.CurrentProject != null)
                {
                    string projectImage = AppServices.Session.CurrentProject.ImagePath;
                    if (!string.IsNullOrWhiteSpace(projectImage))
                    {
                        initial = Path.GetDirectoryName(projectImage);
                    }
                }
            }
            catch (ArgumentException)
            {
                initial = null;
            }

            if (string.IsNullOrWhiteSpace(initial) || !Directory.Exists(initial))
            {
                initial = AppPaths.DataDirectory;
            }

            string path = AppServices.DialogService.OpenFile("选择模板匹配使用的模板图", AppPaths.ImageFilter, initial);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            _vm.SetTemplateImage(node, path);
            RebuildPropertyPanel();
            flowCanvas.Invalidate();
            UpdateSummary();
        }

        /// <summary>模板匹配节点：撤消模板文件，执行时用输入图像中央区域自动取模板。</summary>
        private void UseCenterTemplate(FlowNode node)
        {
            if (node == null)
            {
                return;
            }

            _vm.SetTemplateImage(node, null);
            RebuildPropertyPanel();
            flowCanvas.Invalidate();
            UpdateSummary();
        }

        /// <summary>图像源节点：撤消自选图像，回到工程配置的检测图像。</summary>
        private void UseProjectImage(FlowNode node)
        {
            if (node == null)
            {
                return;
            }

            _vm.SetSourceImage(node, null);
            RebuildPropertyPanel();
            flowCanvas.Invalidate();
            UpdateSummary();
        }

        private static void AddCell(TableLayoutPanel table, ref int row, Control control)
        {
            table.RowCount = row + 1;
            table.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            table.Controls.Add(control, 0, row);
            row++;
        }

        private static string UnitText(NodeParameterSpec spec)
        {
            return string.IsNullOrWhiteSpace(spec.Unit) ? string.Empty : "（" + spec.Unit + "）";
        }

        private static Color StateColor(NodeRunState state)
        {
            switch (state)
            {
                case NodeRunState.Success:
                    return Color.FromArgb(24, 120, 60);
                case NodeRunState.Failed:
                    return Color.FromArgb(190, 40, 40);
                default:
                    return Color.FromArgb(90, 95, 105);
            }
        }

        private NumericUpDown MakeNumericEditor(FlowNode node, NodeParameterSpec spec)
        {
            decimal value = (decimal)node.GetNumber(spec.Key);
            decimal min = (decimal)spec.Min;
            decimal max = (decimal)spec.Max;
            if (value < min || value > max)
            {
                value = Math.Max(min, Math.Min(max, value));
            }

            NumericUpDown editor = new NumericUpDown
            {
                DecimalPlaces = spec.Decimals,
                Minimum = min,
                Maximum = max,
                Increment = spec.Increment <= 0 ? 1m : (decimal)spec.Increment,
                Value = value,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 2, 0, 4),
                Tag = spec.Key
            };

            editor.ValueChanged += (s, e) =>
            {
                if (_syncing)
                {
                    return;
                }

                _syncing = true;
                try
                {
                    _vm.SetNodeNumber(node, spec.Key, (double)editor.Value);
                }
                finally
                {
                    _syncing = false;
                }

                UpdateStatusLabels();
                flowCanvas.Invalidate();
                UpdateSummary();
            };

            return editor;
        }

        private CheckBox MakeCheckEditor(FlowNode node, NodeParameterSpec spec)
        {
            CheckBox editor = new CheckBox
            {
                Text = spec.Label,
                Checked = node.GetBool(spec.Key),
                Dock = DockStyle.Fill,
                Height = 24,
                Margin = new Padding(0, 2, 0, 4)
            };

            editor.CheckedChanged += (s, e) =>
            {
                if (_syncing)
                {
                    return;
                }

                _syncing = true;
                try
                {
                    _vm.SetNodeBool(node, spec.Key, editor.Checked);
                }
                finally
                {
                    _syncing = false;
                }

                UpdateStatusLabels();
                flowCanvas.Invalidate();
                UpdateSummary();
            };

            return editor;
        }

        /// <summary>枚举型参数编辑器（下拉框）：例如结果判定节点的指标 / 运算符。</summary>
        private ComboBox MakeChoiceEditor(FlowNode node, NodeParameterSpec spec)
        {
            ComboBox editor = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Height = 26,
                Margin = new Padding(0, 2, 0, 4)
            };
            editor.Items.AddRange(spec.Options);
            string current = node.GetText(spec.Key);
            int index = editor.Items.IndexOf(current);
            editor.SelectedIndex = index < 0 && editor.Items.Count > 0 ? 0 : index;

            editor.SelectedIndexChanged += (s, e) =>
            {
                if (_syncing || editor.SelectedIndex < 0)
                {
                    return;
                }

                _syncing = true;
                try
                {
                    _vm.SetNodeText(node, spec.Key, editor.SelectedItem == null ? string.Empty : editor.SelectedItem.ToString());
                }
                finally
                {
                    _syncing = false;
                }

                UpdateStatusLabels();
                flowCanvas.Invalidate();
                UpdateSummary();

                // 判定规则变了：面板上那句“当前判定规则”要跟着更新
                if (node.Type == FlowNodeType.Result)
                {
                    RebuildPropertyPanel();
                }
            };

            return editor;
        }

        private void ResetNodeParameters(FlowNode node)
        {
            if (node == null)
            {
                return;
            }

            _syncing = true;
            try
            {
                foreach (NodeParameterSpec spec in FlowCatalog.GetParameterSpecs(node.Type))
                {
                    if (spec.Kind == NodeParameterKind.Number)
                    {
                        _vm.SetNodeNumber(node, spec.Key, spec.DefaultNumber);
                    }
                    else if (spec.Kind == NodeParameterKind.Choice)
                    {
                        _vm.SetNodeText(node, spec.Key, spec.DefaultText);
                    }
                    else
                    {
                        _vm.SetNodeBool(node, spec.Key, spec.DefaultBool);
                    }
                }
            }
            finally
            {
                _syncing = false;
            }

            RebuildPropertyPanel();
            UpdateStatusLabels();
            flowCanvas.Invalidate();
            lblStatus.Text = string.Format("已恢复“{0}”的默认参数，重新执行流程后生效。", node.Title);
        }

        /// <summary>只刷新属性面板中的状态 / 结果文字，避免编辑参数时重建控件。</summary>
        private void UpdateStatusLabels()
        {
            FlowNode node = _vm.SelectedNode;
            Label state = FindControlByName(panelProps, "lblPropState") as Label;
            if (state != null && node != null)
            {
                state.Text = _vm.SelectedStateText;
                state.ForeColor = StateColor(node.RunState);
            }

            Label result = FindControlByName(panelProps, "lblPropResult") as Label;
            if (result != null)
            {
                result.Text = _vm.SelectedResultText;
            }

            Label neighbors = FindControlByName(panelProps, "lblPropNeighbors") as Label;
            if (neighbors != null)
            {
                neighbors.Text = "流程连线：" + _vm.SelectedFlowNeighbors;
            }

            Label sourceImage = FindControlByName(panelProps, "lblSourceImage") as Label;
            if (sourceImage != null)
            {
                sourceImage.Text = _vm.SelectedSourceImageText;
            }
        }

        private static Control FindControlByName(Control root, string name)
        {
            foreach (Control control in GetAllChildren(root))
            {
                if (control.Name == name)
                {
                    return control;
                }
            }

            return null;
        }

        #endregion

        #region 顶部命令

        private void RunFlow()
        {
            _vm.RunWholeProject();
            AfterRun();
        }

        /// <summary>运行单个流程：起点 → 当前选中节点。</summary>
        private void RunChain()
        {
            _vm.RunSelectedChain();
            AfterRun();
        }

        /// <summary>运行选中工具：只执行当前选中的工具节点。</summary>
        private void RunTool()
        {
            _vm.RunSelectedTool();
            AfterRun();
        }

        private void AfterRun()
        {
            flowCanvas.Invalidate();
            RebuildPropertyPanel();
            UpdateSummary();
            UpdateJobBar();
            lblStatus.Text = _vm.StatusText;

            // 运行完直接回到结果图页签
            if (_imageTabIndex != 0)
            {
                ApplyImageTab(0);
            }
        }

        private void SaveProject()
        {
            _vm.SaveCommand.Execute(null);
            UpdateSummary();
        }

        private void LoadDemoFlow()
        {
            _vm.ResetDemoCommand.Execute(null);
            flowCanvas.Flow = _vm.Flow;
            _structureSignature = ComputeSignature(_vm.Flow);
            RebuildPropertyPanel();
            UpdateSummary();
        }

        private void ClearFlow()
        {
            _vm.ClearCommand.Execute(null);
            flowCanvas.Flow = _vm.Flow;
            _structureSignature = ComputeSignature(_vm.Flow);
            RebuildPropertyPanel();
            UpdateSummary();
        }

        private void SaveViewerImage(Bitmap bitmap)
        {
            if (bitmap == null)
            {
                return;
            }

            string path = AppServices.DialogService.SaveFile("保存图像",
                "PNG 图像|*.png|JPEG 图像|*.jpg", "vision_result.png", AppPaths.DataDirectory);
            if (string.IsNullOrWhiteSpace(path))
            {
                return;
            }

            try
            {
                ImageFormat format = path.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase) ||
                    path.EndsWith(".jpeg", StringComparison.OrdinalIgnoreCase)
                    ? ImageFormat.Jpeg
                    : ImageFormat.Png;
                bitmap.Save(path, format);
                lblStatus.Text = "图像已保存：" + path;
            }
            catch (Exception ex)
            {
                AppServices.Log.Error("保存图像失败", ex);
                AppServices.DialogService.ShowError("保存图像失败：" + ex.Message);
            }
        }

        #endregion
    }
}
