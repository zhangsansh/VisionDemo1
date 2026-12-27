namespace VisionDemo1.Views.Pages
{
    partial class ImageAnalysisUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.groupParam = new System.Windows.Forms.GroupBox();
            this.tlpParam = new System.Windows.Forms.TableLayoutPanel();
            this.lblThreshold = new System.Windows.Forms.Label();
            this.nudThreshold = new System.Windows.Forms.NumericUpDown();
            this.lblBlur = new System.Windows.Forms.Label();
            this.nudBlur = new System.Windows.Forms.NumericUpDown();
            this.lblEdgeLow = new System.Windows.Forms.Label();
            this.nudEdgeLow = new System.Windows.Forms.NumericUpDown();
            this.lblEdgeHigh = new System.Windows.Forms.Label();
            this.nudEdgeHigh = new System.Windows.Forms.NumericUpDown();
            this.lblMinArea = new System.Windows.Forms.Label();
            this.nudMinArea = new System.Windows.Forms.NumericUpDown();
            this.lblPixel = new System.Windows.Forms.Label();
            this.nudPixel = new System.Windows.Forms.NumericUpDown();
            this.lblScore = new System.Windows.Forms.Label();
            this.nudScore = new System.Windows.Forms.NumericUpDown();
            this.chkAdaptive = new System.Windows.Forms.CheckBox();
            this.chkInvert = new System.Windows.Forms.CheckBox();
            this.chkUseRoi = new System.Windows.Forms.CheckBox();
            this.panelParamButtons = new System.Windows.Forms.Panel();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnAnalyze = new System.Windows.Forms.Button();
            this.btnSaveResult = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.tabImages = new System.Windows.Forms.TabControl();
            this.tabSource = new System.Windows.Forms.TabPage();
            this.pbSource = new System.Windows.Forms.PictureBox();
            this.tabProcessed = new System.Windows.Forms.TabPage();
            this.pbProcessed = new System.Windows.Forms.PictureBox();
            this.groupMetrics = new System.Windows.Forms.GroupBox();
            this.dgvMetrics = new System.Windows.Forms.DataGridView();
            this.colMetricName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMetricValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMetricUnit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMetricRemark = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panelStatus = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblImageName = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            this.groupParam.SuspendLayout();
            this.tlpParam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBlur)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeLow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeHigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScore)).BeginInit();
            this.panelParamButtons.SuspendLayout();
            this.tabImages.SuspendLayout();
            this.tabSource.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbSource)).BeginInit();
            this.tabProcessed.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbProcessed)).BeginInit();
            this.groupMetrics.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMetrics)).BeginInit();
            this.panelStatus.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitMain.Location = new System.Drawing.Point(0, 0);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.groupParam);
            this.splitMain.Panel1.Padding = new System.Windows.Forms.Padding(6);
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.tabImages);
            this.splitMain.Panel2.Controls.Add(this.groupMetrics);
            this.splitMain.Panel2.Controls.Add(this.panelStatus);
            this.splitMain.Size = new System.Drawing.Size(1000, 640);
            this.splitMain.SplitterDistance = 330;
            this.splitMain.TabIndex = 0;
            // 
            // groupParam
            // 
            this.groupParam.Controls.Add(this.tlpParam);
            this.groupParam.Controls.Add(this.panelParamButtons);
            this.groupParam.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupParam.Location = new System.Drawing.Point(6, 6);
            this.groupParam.Name = "groupParam";
            this.groupParam.Padding = new System.Windows.Forms.Padding(8);
            this.groupParam.Size = new System.Drawing.Size(318, 628);
            this.groupParam.TabIndex = 0;
            this.groupParam.TabStop = false;
            this.groupParam.Text = "算法参数（随工程保存）";
            // 
            // tlpParam
            // 
            this.tlpParam.ColumnCount = 2;
            this.tlpParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 52F));
            this.tlpParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48F));
            this.tlpParam.Controls.Add(this.lblThreshold, 0, 0);
            this.tlpParam.Controls.Add(this.nudThreshold, 1, 0);
            this.tlpParam.Controls.Add(this.lblBlur, 0, 1);
            this.tlpParam.Controls.Add(this.nudBlur, 1, 1);
            this.tlpParam.Controls.Add(this.lblEdgeLow, 0, 2);
            this.tlpParam.Controls.Add(this.nudEdgeLow, 1, 2);
            this.tlpParam.Controls.Add(this.lblEdgeHigh, 0, 3);
            this.tlpParam.Controls.Add(this.nudEdgeHigh, 1, 3);
            this.tlpParam.Controls.Add(this.lblMinArea, 0, 4);
            this.tlpParam.Controls.Add(this.nudMinArea, 1, 4);
            this.tlpParam.Controls.Add(this.lblPixel, 0, 5);
            this.tlpParam.Controls.Add(this.nudPixel, 1, 5);
            this.tlpParam.Controls.Add(this.lblScore, 0, 6);
            this.tlpParam.Controls.Add(this.nudScore, 1, 6);
            this.tlpParam.Controls.Add(this.chkAdaptive, 0, 7);
            this.tlpParam.Controls.Add(this.chkInvert, 0, 8);
            this.tlpParam.Controls.Add(this.chkUseRoi, 0, 9);
            this.tlpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpParam.Location = new System.Drawing.Point(8, 31);
            this.tlpParam.Name = "tlpParam";
            this.tlpParam.RowCount = 10;
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 34F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.tlpParam.Size = new System.Drawing.Size(302, 328);
            this.tlpParam.TabIndex = 0;
            // 
            // lblThreshold
            // 
            this.lblThreshold.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(3, 5);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(82, 24);
            this.lblThreshold.TabIndex = 0;
            this.lblThreshold.Text = "二值阈值";
            // 
            // nudThreshold
            // 
            this.nudThreshold.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudThreshold.Location = new System.Drawing.Point(160, 3);
            this.nudThreshold.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudThreshold.Name = "nudThreshold";
            this.nudThreshold.Size = new System.Drawing.Size(139, 30);
            this.nudThreshold.TabIndex = 1;
            this.nudThreshold.Value = new decimal(new int[] {
            128,
            0,
            0,
            0});
            // 
            // lblBlur
            // 
            this.lblBlur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBlur.AutoSize = true;
            this.lblBlur.Location = new System.Drawing.Point(3, 39);
            this.lblBlur.Name = "lblBlur";
            this.lblBlur.Size = new System.Drawing.Size(112, 24);
            this.lblBlur.TabIndex = 2;
            this.lblBlur.Text = "滤波核(奇数)";
            // 
            // nudBlur
            // 
            this.nudBlur.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudBlur.Location = new System.Drawing.Point(160, 37);
            this.nudBlur.Maximum = new decimal(new int[] {
            31,
            0,
            0,
            0});
            this.nudBlur.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudBlur.Name = "nudBlur";
            this.nudBlur.Size = new System.Drawing.Size(139, 30);
            this.nudBlur.TabIndex = 3;
            this.nudBlur.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // lblEdgeLow
            // 
            this.lblEdgeLow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEdgeLow.AutoSize = true;
            this.lblEdgeLow.Location = new System.Drawing.Point(3, 73);
            this.lblEdgeLow.Name = "lblEdgeLow";
            this.lblEdgeLow.Size = new System.Drawing.Size(123, 24);
            this.lblEdgeLow.TabIndex = 4;
            this.lblEdgeLow.Text = "Canny 低阈值";
            // 
            // nudEdgeLow
            // 
            this.nudEdgeLow.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudEdgeLow.Location = new System.Drawing.Point(160, 71);
            this.nudEdgeLow.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudEdgeLow.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudEdgeLow.Name = "nudEdgeLow";
            this.nudEdgeLow.Size = new System.Drawing.Size(139, 30);
            this.nudEdgeLow.TabIndex = 5;
            this.nudEdgeLow.Value = new decimal(new int[] {
            50,
            0,
            0,
            0});
            // 
            // lblEdgeHigh
            // 
            this.lblEdgeHigh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEdgeHigh.AutoSize = true;
            this.lblEdgeHigh.Location = new System.Drawing.Point(3, 107);
            this.lblEdgeHigh.Name = "lblEdgeHigh";
            this.lblEdgeHigh.Size = new System.Drawing.Size(123, 24);
            this.lblEdgeHigh.TabIndex = 6;
            this.lblEdgeHigh.Text = "Canny 高阈值";
            // 
            // nudEdgeHigh
            // 
            this.nudEdgeHigh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudEdgeHigh.Location = new System.Drawing.Point(160, 105);
            this.nudEdgeHigh.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.nudEdgeHigh.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudEdgeHigh.Name = "nudEdgeHigh";
            this.nudEdgeHigh.Size = new System.Drawing.Size(139, 30);
            this.nudEdgeHigh.TabIndex = 7;
            this.nudEdgeHigh.Value = new decimal(new int[] {
            150,
            0,
            0,
            0});
            // 
            // lblMinArea
            // 
            this.lblMinArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMinArea.AutoSize = true;
            this.lblMinArea.Location = new System.Drawing.Point(3, 141);
            this.lblMinArea.Name = "lblMinArea";
            this.lblMinArea.Size = new System.Drawing.Size(118, 24);
            this.lblMinArea.TabIndex = 8;
            this.lblMinArea.Text = "最小轮廓面积";
            // 
            // nudMinArea
            // 
            this.nudMinArea.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudMinArea.DecimalPlaces = 1;
            this.nudMinArea.Location = new System.Drawing.Point(160, 139);
            this.nudMinArea.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.nudMinArea.Name = "nudMinArea";
            this.nudMinArea.Size = new System.Drawing.Size(139, 30);
            this.nudMinArea.TabIndex = 9;
            this.nudMinArea.Value = new decimal(new int[] {
            120,
            0,
            0,
            0});
            // 
            // lblPixel
            // 
            this.lblPixel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPixel.AutoSize = true;
            this.lblPixel.Location = new System.Drawing.Point(3, 175);
            this.lblPixel.Name = "lblPixel";
            this.lblPixel.Size = new System.Drawing.Size(145, 24);
            this.lblPixel.TabIndex = 10;
            this.lblPixel.Text = "像素当量mm/px";
            // 
            // nudPixel
            // 
            this.nudPixel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudPixel.DecimalPlaces = 4;
            this.nudPixel.Increment = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.nudPixel.Location = new System.Drawing.Point(160, 173);
            this.nudPixel.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            262144});
            this.nudPixel.Name = "nudPixel";
            this.nudPixel.Size = new System.Drawing.Size(139, 30);
            this.nudPixel.TabIndex = 11;
            this.nudPixel.Value = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            // 
            // lblScore
            // 
            this.lblScore.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(3, 209);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(113, 24);
            this.lblScore.TabIndex = 12;
            this.lblScore.Text = "OK 评分阈值";
            // 
            // nudScore
            // 
            this.nudScore.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.nudScore.DecimalPlaces = 1;
            this.nudScore.Location = new System.Drawing.Point(160, 207);
            this.nudScore.Name = "nudScore";
            this.nudScore.Size = new System.Drawing.Size(139, 30);
            this.nudScore.TabIndex = 13;
            this.nudScore.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // chkAdaptive
            // 
            this.chkAdaptive.AutoSize = true;
            this.tlpParam.SetColumnSpan(this.chkAdaptive, 2);
            this.chkAdaptive.Location = new System.Drawing.Point(3, 241);
            this.chkAdaptive.Name = "chkAdaptive";
            this.chkAdaptive.Size = new System.Drawing.Size(162, 24);
            this.chkAdaptive.TabIndex = 14;
            this.chkAdaptive.Text = "使用自适应阈值";
            this.chkAdaptive.UseVisualStyleBackColor = true;
            // 
            // chkInvert
            // 
            this.chkInvert.AutoSize = true;
            this.tlpParam.SetColumnSpan(this.chkInvert, 2);
            this.chkInvert.Location = new System.Drawing.Point(3, 271);
            this.chkInvert.Name = "chkInvert";
            this.chkInvert.Size = new System.Drawing.Size(126, 24);
            this.chkInvert.TabIndex = 15;
            this.chkInvert.Text = "二值化反相";
            this.chkInvert.UseVisualStyleBackColor = true;
            // 
            // chkUseRoi
            // 
            this.chkUseRoi.AutoSize = true;
            this.chkUseRoi.Checked = true;
            this.chkUseRoi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.tlpParam.SetColumnSpan(this.chkUseRoi, 2);
            this.chkUseRoi.Location = new System.Drawing.Point(3, 301);
            this.chkUseRoi.Name = "chkUseRoi";
            this.chkUseRoi.Size = new System.Drawing.Size(204, 24);
            this.chkUseRoi.TabIndex = 16;
            this.chkUseRoi.Text = "仅在 ROI 区域内分析";
            this.chkUseRoi.UseVisualStyleBackColor = true;
            // 
            // panelParamButtons
            // 
            this.panelParamButtons.Controls.Add(this.btnLoadImage);
            this.panelParamButtons.Controls.Add(this.btnAnalyze);
            this.panelParamButtons.Controls.Add(this.btnSaveResult);
            this.panelParamButtons.Controls.Add(this.btnReset);
            this.panelParamButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelParamButtons.Location = new System.Drawing.Point(8, 470);
            this.panelParamButtons.Name = "panelParamButtons";
            this.panelParamButtons.Size = new System.Drawing.Size(302, 150);
            this.panelParamButtons.TabIndex = 1;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(0, 6);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(145, 36);
            this.btnLoadImage.TabIndex = 0;
            this.btnLoadImage.Text = "加载图像";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            // 
            // btnAnalyze
            // 
            this.btnAnalyze.Location = new System.Drawing.Point(152, 6);
            this.btnAnalyze.Name = "btnAnalyze";
            this.btnAnalyze.Size = new System.Drawing.Size(145, 36);
            this.btnAnalyze.TabIndex = 1;
            this.btnAnalyze.Text = "执行分析";
            this.btnAnalyze.UseVisualStyleBackColor = true;
            // 
            // btnSaveResult
            // 
            this.btnSaveResult.Location = new System.Drawing.Point(0, 50);
            this.btnSaveResult.Name = "btnSaveResult";
            this.btnSaveResult.Size = new System.Drawing.Size(145, 32);
            this.btnSaveResult.TabIndex = 2;
            this.btnSaveResult.Text = "保存结果图像";
            this.btnSaveResult.UseVisualStyleBackColor = true;
            // 
            // btnReset
            // 
            this.btnReset.Location = new System.Drawing.Point(152, 50);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new System.Drawing.Size(145, 32);
            this.btnReset.TabIndex = 3;
            this.btnReset.Text = "清空结果";
            this.btnReset.UseVisualStyleBackColor = true;
            // 
            // tabImages
            // 
            this.tabImages.Controls.Add(this.tabSource);
            this.tabImages.Controls.Add(this.tabProcessed);
            this.tabImages.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabImages.Location = new System.Drawing.Point(0, 28);
            this.tabImages.Name = "tabImages";
            this.tabImages.SelectedIndex = 0;
            this.tabImages.Size = new System.Drawing.Size(666, 410);
            this.tabImages.TabIndex = 0;
            // 
            // tabSource
            // 
            this.tabSource.Controls.Add(this.pbSource);
            this.tabSource.Location = new System.Drawing.Point(4, 33);
            this.tabSource.Name = "tabSource";
            this.tabSource.Padding = new System.Windows.Forms.Padding(3);
            this.tabSource.Size = new System.Drawing.Size(658, 373);
            this.tabSource.TabIndex = 0;
            this.tabSource.Text = "原图（ROI 区域）";
            this.tabSource.UseVisualStyleBackColor = true;
            // 
            // pbSource
            // 
            this.pbSource.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.pbSource.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbSource.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbSource.Location = new System.Drawing.Point(3, 3);
            this.pbSource.Name = "pbSource";
            this.pbSource.Size = new System.Drawing.Size(652, 367);
            this.pbSource.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbSource.TabIndex = 0;
            this.pbSource.TabStop = false;
            // 
            // tabProcessed
            // 
            this.tabProcessed.Controls.Add(this.pbProcessed);
            this.tabProcessed.Location = new System.Drawing.Point(4, 28);
            this.tabProcessed.Name = "tabProcessed";
            this.tabProcessed.Padding = new System.Windows.Forms.Padding(3);
            this.tabProcessed.Size = new System.Drawing.Size(658, 378);
            this.tabProcessed.TabIndex = 1;
            this.tabProcessed.Text = "处理结果（轮廓标注）";
            this.tabProcessed.UseVisualStyleBackColor = true;
            // 
            // pbProcessed
            // 
            this.pbProcessed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(44)))), ((int)(((byte)(52)))));
            this.pbProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbProcessed.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbProcessed.Location = new System.Drawing.Point(3, 3);
            this.pbProcessed.Name = "pbProcessed";
            this.pbProcessed.Size = new System.Drawing.Size(652, 372);
            this.pbProcessed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbProcessed.TabIndex = 0;
            this.pbProcessed.TabStop = false;
            // 
            // groupMetrics
            // 
            this.groupMetrics.Controls.Add(this.dgvMetrics);
            this.groupMetrics.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupMetrics.Location = new System.Drawing.Point(0, 438);
            this.groupMetrics.Name = "groupMetrics";
            this.groupMetrics.Padding = new System.Windows.Forms.Padding(6);
            this.groupMetrics.Size = new System.Drawing.Size(666, 202);
            this.groupMetrics.TabIndex = 1;
            this.groupMetrics.TabStop = false;
            this.groupMetrics.Text = "测量指标";
            // 
            // dgvMetrics
            // 
            this.dgvMetrics.AllowUserToAddRows = false;
            this.dgvMetrics.AllowUserToDeleteRows = false;
            this.dgvMetrics.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMetrics.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMetrics.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colMetricName,
            this.colMetricValue,
            this.colMetricUnit,
            this.colMetricRemark});
            this.dgvMetrics.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvMetrics.Location = new System.Drawing.Point(6, 29);
            this.dgvMetrics.MultiSelect = false;
            this.dgvMetrics.Name = "dgvMetrics";
            this.dgvMetrics.ReadOnly = true;
            this.dgvMetrics.RowHeadersVisible = false;
            this.dgvMetrics.RowHeadersWidth = 62;
            this.dgvMetrics.RowTemplate.Height = 24;
            this.dgvMetrics.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMetrics.Size = new System.Drawing.Size(654, 167);
            this.dgvMetrics.TabIndex = 0;
            // 
            // colMetricName
            // 
            this.colMetricName.DataPropertyName = "Name";
            this.colMetricName.HeaderText = "指标";
            this.colMetricName.MinimumWidth = 8;
            this.colMetricName.Name = "colMetricName";
            this.colMetricName.ReadOnly = true;
            // 
            // colMetricValue
            // 
            this.colMetricValue.DataPropertyName = "Value";
            this.colMetricValue.HeaderText = "数值";
            this.colMetricValue.MinimumWidth = 8;
            this.colMetricValue.Name = "colMetricValue";
            this.colMetricValue.ReadOnly = true;
            // 
            // colMetricUnit
            // 
            this.colMetricUnit.DataPropertyName = "Unit";
            this.colMetricUnit.HeaderText = "单位";
            this.colMetricUnit.MinimumWidth = 8;
            this.colMetricUnit.Name = "colMetricUnit";
            this.colMetricUnit.ReadOnly = true;
            // 
            // colMetricRemark
            // 
            this.colMetricRemark.DataPropertyName = "Remark";
            this.colMetricRemark.HeaderText = "说明";
            this.colMetricRemark.MinimumWidth = 8;
            this.colMetricRemark.Name = "colMetricRemark";
            this.colMetricRemark.ReadOnly = true;
            // 
            // panelStatus
            // 
            this.panelStatus.Controls.Add(this.lblStatus);
            this.panelStatus.Controls.Add(this.lblResult);
            this.panelStatus.Controls.Add(this.lblImageName);
            this.panelStatus.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStatus.Location = new System.Drawing.Point(0, 0);
            this.panelStatus.Name = "panelStatus";
            this.panelStatus.Size = new System.Drawing.Size(666, 28);
            this.panelStatus.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblStatus.Location = new System.Drawing.Point(180, 5);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(344, 20);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "请先加载图像";
            // 
            // lblResult
            // 
            this.lblResult.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblResult.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblResult.Location = new System.Drawing.Point(530, 4);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(124, 22);
            this.lblResult.TabIndex = 1;
            this.lblResult.Text = "待分析";
            this.lblResult.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblImageName
            // 
            this.lblImageName.AutoSize = true;
            this.lblImageName.Location = new System.Drawing.Point(6, 5);
            this.lblImageName.Name = "lblImageName";
            this.lblImageName.Size = new System.Drawing.Size(136, 24);
            this.lblImageName.TabIndex = 0;
            this.lblImageName.Text = "（未加载图像）";
            // 
            // ImageAnalysisUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitMain);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "ImageAnalysisUC";
            this.Size = new System.Drawing.Size(1000, 640);
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).EndInit();
            this.splitMain.ResumeLayout(false);
            this.groupParam.ResumeLayout(false);
            this.tlpParam.ResumeLayout(false);
            this.tlpParam.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBlur)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeLow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeHigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScore)).EndInit();
            this.panelParamButtons.ResumeLayout(false);
            this.tabImages.ResumeLayout(false);
            this.tabSource.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbSource)).EndInit();
            this.tabProcessed.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbProcessed)).EndInit();
            this.groupMetrics.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMetrics)).EndInit();
            this.panelStatus.ResumeLayout(false);
            this.panelStatus.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.GroupBox groupParam;
        private System.Windows.Forms.TableLayoutPanel tlpParam;
        private System.Windows.Forms.Label lblThreshold;
        private System.Windows.Forms.NumericUpDown nudThreshold;
        private System.Windows.Forms.Label lblBlur;
        private System.Windows.Forms.NumericUpDown nudBlur;
        private System.Windows.Forms.Label lblEdgeLow;
        private System.Windows.Forms.NumericUpDown nudEdgeLow;
        private System.Windows.Forms.Label lblEdgeHigh;
        private System.Windows.Forms.NumericUpDown nudEdgeHigh;
        private System.Windows.Forms.Label lblMinArea;
        private System.Windows.Forms.NumericUpDown nudMinArea;
        private System.Windows.Forms.Label lblPixel;
        private System.Windows.Forms.NumericUpDown nudPixel;
        private System.Windows.Forms.Label lblScore;
        private System.Windows.Forms.NumericUpDown nudScore;
        private System.Windows.Forms.CheckBox chkAdaptive;
        private System.Windows.Forms.CheckBox chkInvert;
        private System.Windows.Forms.CheckBox chkUseRoi;
        private System.Windows.Forms.Panel panelParamButtons;
        private System.Windows.Forms.Button btnAnalyze;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnSaveResult;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.TabControl tabImages;
        private System.Windows.Forms.TabPage tabSource;
        private System.Windows.Forms.PictureBox pbSource;
        private System.Windows.Forms.TabPage tabProcessed;
        private System.Windows.Forms.PictureBox pbProcessed;
        private System.Windows.Forms.GroupBox groupMetrics;
        private System.Windows.Forms.DataGridView dgvMetrics;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricUnit;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMetricRemark;
        private System.Windows.Forms.Panel panelStatus;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblImageName;
    }
}
