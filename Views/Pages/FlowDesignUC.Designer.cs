namespace VisionDemo1.Views.Pages
{
    partial class FlowDesignUC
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
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblSummary = new System.Windows.Forms.Label();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDemo = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.panelPalette = new System.Windows.Forms.Panel();
            this.lstPalette = new System.Windows.Forms.ListBox();
            this.lblPaletteTitle = new System.Windows.Forms.Label();
            this.splitVertical = new System.Windows.Forms.SplitContainer();
            this.panelCanvasHost = new System.Windows.Forms.Panel();
            this.flowCanvas = new VisionDemo1.Views.Controls.FlowCanvas();
            this.panelSteps = new System.Windows.Forms.Panel();
            this.lvSteps = new System.Windows.Forms.ListView();
            this.colIndex = new System.Windows.Forms.ColumnHeader();
            this.colNode = new System.Windows.Forms.ColumnHeader();
            this.colMessage = new System.Windows.Forms.ColumnHeader();
            this.colElapsed = new System.Windows.Forms.ColumnHeader();
            this.lblStepsTitle = new System.Windows.Forms.Label();
            this.panelPreview = new System.Windows.Forms.Panel();
            this.pbPreview = new System.Windows.Forms.PictureBox();
            this.lblPreviewTitle = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.panelPalette.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitVertical)).BeginInit();
            this.splitVertical.Panel1.SuspendLayout();
            this.splitVertical.Panel2.SuspendLayout();
            this.splitVertical.SuspendLayout();
            this.panelCanvasHost.SuspendLayout();
            this.panelSteps.SuspendLayout();
            this.panelPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblHeader);
            this.panelTop.Controls.Add(this.lblSummary);
            this.panelTop.Controls.Add(this.btnRun);
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.btnDemo);
            this.panelTop.Controls.Add(this.btnClear);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 42);
            this.panelTop.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(4, 10);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(120, 19);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "可视化流程编排";
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSummary.ForeColor = System.Drawing.Color.DimGray;
            this.lblSummary.Location = new System.Drawing.Point(448, 11);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(208, 20);
            this.lblSummary.TabIndex = 1;
            this.lblSummary.Text = "节点 0 个 · 连线 0 条";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnRun
            // 
            this.btnRun.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRun.Location = new System.Drawing.Point(660, 4);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(88, 32);
            this.btnRun.TabIndex = 2;
            this.btnRun.Text = "执行流程";
            this.btnRun.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSave.Location = new System.Drawing.Point(752, 4);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(88, 32);
            this.btnSave.TabIndex = 3;
            this.btnSave.Text = "保存工程";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDemo
            // 
            this.btnDemo.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDemo.Location = new System.Drawing.Point(844, 4);
            this.btnDemo.Name = "btnDemo";
            this.btnDemo.Size = new System.Drawing.Size(76, 32);
            this.btnDemo.TabIndex = 4;
            this.btnDemo.Text = "示例流程";
            this.btnDemo.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClear.Location = new System.Drawing.Point(924, 4);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(68, 32);
            this.btnClear.TabIndex = 5;
            this.btnClear.Text = "清空";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // panelPalette
            // 
            this.panelPalette.Controls.Add(this.lstPalette);
            this.panelPalette.Controls.Add(this.lblPaletteTitle);
            this.panelPalette.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelPalette.Location = new System.Drawing.Point(0, 0);
            this.panelPalette.Name = "panelPalette";
            this.panelPalette.Padding = new System.Windows.Forms.Padding(6, 0, 6, 6);
            this.panelPalette.Size = new System.Drawing.Size(176, 332);
            this.panelPalette.TabIndex = 0;
            // 
            // lstPalette
            // 
            this.lstPalette.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstPalette.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPalette.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstPalette.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.lstPalette.FormattingEnabled = true;
            this.lstPalette.ItemHeight = 40;
            this.lstPalette.Location = new System.Drawing.Point(6, 26);
            this.lstPalette.Name = "lstPalette";
            this.lstPalette.Size = new System.Drawing.Size(164, 300);
            this.lstPalette.TabIndex = 1;
            // 
            // lblPaletteTitle
            // 
            this.lblPaletteTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPaletteTitle.ForeColor = System.Drawing.Color.DimGray;
            this.lblPaletteTitle.Location = new System.Drawing.Point(6, 0);
            this.lblPaletteTitle.Name = "lblPaletteTitle";
            this.lblPaletteTitle.Size = new System.Drawing.Size(164, 26);
            this.lblPaletteTitle.TabIndex = 0;
            this.lblPaletteTitle.Text = "功能节点（拖到画布）";
            this.lblPaletteTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // splitVertical
            // 
            this.splitVertical.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitVertical.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitVertical.Location = new System.Drawing.Point(0, 42);
            this.splitVertical.Name = "splitVertical";
            this.splitVertical.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitVertical.Panel1
            // 
            this.splitVertical.Panel1.Controls.Add(this.panelCanvasHost);
            this.splitVertical.Panel1.Controls.Add(this.panelPalette);
            this.splitVertical.Panel1.Padding = new System.Windows.Forms.Padding(4);
            // 
            // splitVertical.Panel2
            // 
            this.splitVertical.Panel2.Controls.Add(this.panelSteps);
            this.splitVertical.Panel2.Controls.Add(this.panelPreview);
            this.splitVertical.Panel2MinSize = 180;
            this.splitVertical.Size = new System.Drawing.Size(1000, 572);
            this.splitVertical.SplitterDistance = 332;
            this.splitVertical.TabIndex = 1;
            // 
            // panelCanvasHost
            // 
            this.panelCanvasHost.BackColor = System.Drawing.Color.White;
            this.panelCanvasHost.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelCanvasHost.Controls.Add(this.flowCanvas);
            this.panelCanvasHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelCanvasHost.Location = new System.Drawing.Point(180, 4);
            this.panelCanvasHost.Name = "panelCanvasHost";
            this.panelCanvasHost.Padding = new System.Windows.Forms.Padding(1);
            this.panelCanvasHost.Size = new System.Drawing.Size(816, 324);
            this.panelCanvasHost.TabIndex = 1;
            // 
            // flowCanvas
            // 
            this.flowCanvas.AllowDrop = true;
            this.flowCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCanvas.Location = new System.Drawing.Point(1, 1);
            this.flowCanvas.Name = "flowCanvas";
            this.flowCanvas.Size = new System.Drawing.Size(812, 320);
            this.flowCanvas.TabIndex = 0;
            this.flowCanvas.Text = "flowCanvas";
            // 
            // panelSteps
            // 
            this.panelSteps.Controls.Add(this.lvSteps);
            this.panelSteps.Controls.Add(this.lblStepsTitle);
            this.panelSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSteps.Location = new System.Drawing.Point(420, 0);
            this.panelSteps.Name = "panelSteps";
            this.panelSteps.Size = new System.Drawing.Size(580, 236);
            this.panelSteps.TabIndex = 1;
            // 
            // lvSteps
            // 
            this.lvSteps.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colIndex,
            this.colNode,
            this.colMessage,
            this.colElapsed});
            this.lvSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lvSteps.FullRowSelect = true;
            this.lvSteps.GridLines = true;
            this.lvSteps.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.Nonclickable;
            this.lvSteps.HideSelection = false;
            this.lvSteps.Location = new System.Drawing.Point(0, 22);
            this.lvSteps.Name = "lvSteps";
            this.lvSteps.Size = new System.Drawing.Size(580, 214);
            this.lvSteps.TabIndex = 1;
            this.lvSteps.UseCompatibleStateImageBehavior = false;
            this.lvSteps.View = System.Windows.Forms.View.Details;
            // 
            // colIndex
            // 
            this.colIndex.Text = "#";
            this.colIndex.Width = 34;
            // 
            // colNode
            // 
            this.colNode.Text = "节点";
            this.colNode.Width = 90;
            // 
            // colMessage
            // 
            this.colMessage.Text = "结果";
            this.colMessage.Width = 366;
            // 
            // colElapsed
            // 
            this.colElapsed.Text = "耗时";
            this.colElapsed.Width = 56;
            // 
            // lblStepsTitle
            // 
            this.lblStepsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStepsTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblStepsTitle.Location = new System.Drawing.Point(0, 0);
            this.lblStepsTitle.Name = "lblStepsTitle";
            this.lblStepsTitle.Size = new System.Drawing.Size(580, 22);
            this.lblStepsTitle.TabIndex = 0;
            this.lblStepsTitle.Text = "执行明细";
            this.lblStepsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelPreview
            // 
            this.panelPreview.Controls.Add(this.pbPreview);
            this.panelPreview.Controls.Add(this.lblPreviewTitle);
            this.panelPreview.Dock = System.Windows.Forms.DockStyle.Left;
            this.panelPreview.Location = new System.Drawing.Point(0, 0);
            this.panelPreview.Name = "panelPreview";
            this.panelPreview.Padding = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.panelPreview.Size = new System.Drawing.Size(420, 236);
            this.panelPreview.TabIndex = 0;
            // 
            // pbPreview
            // 
            this.pbPreview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(242)))), ((int)(((byte)(245)))));
            this.pbPreview.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pbPreview.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pbPreview.Location = new System.Drawing.Point(0, 22);
            this.pbPreview.Name = "pbPreview";
            this.pbPreview.Size = new System.Drawing.Size(416, 214);
            this.pbPreview.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbPreview.TabIndex = 1;
            this.pbPreview.TabStop = false;
            // 
            // lblPreviewTitle
            // 
            this.lblPreviewTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPreviewTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPreviewTitle.Location = new System.Drawing.Point(0, 0);
            this.lblPreviewTitle.Name = "lblPreviewTitle";
            this.lblPreviewTitle.Size = new System.Drawing.Size(416, 22);
            this.lblPreviewTitle.TabIndex = 0;
            this.lblPreviewTitle.Text = "流程输出图像（最后一步标注结果）";
            this.lblPreviewTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 614);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1000, 26);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "就绪";
            // 
            // FlowDesignUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.splitVertical);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "FlowDesignUC";
            this.Size = new System.Drawing.Size(1000, 640);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.panelPalette.ResumeLayout(false);
            this.splitVertical.Panel1.ResumeLayout(false);
            this.splitVertical.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitVertical)).EndInit();
            this.splitVertical.ResumeLayout(false);
            this.panelCanvasHost.ResumeLayout(false);
            this.panelSteps.ResumeLayout(false);
            this.panelPreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pbPreview)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDemo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel panelPalette;
        private System.Windows.Forms.ListBox lstPalette;
        private System.Windows.Forms.Label lblPaletteTitle;
        private System.Windows.Forms.SplitContainer splitVertical;
        private System.Windows.Forms.Panel panelCanvasHost;
        private VisionDemo1.Views.Controls.FlowCanvas flowCanvas;
        private System.Windows.Forms.Panel panelSteps;
        private System.Windows.Forms.ListView lvSteps;
        private System.Windows.Forms.ColumnHeader colIndex;
        private System.Windows.Forms.ColumnHeader colNode;
        private System.Windows.Forms.ColumnHeader colMessage;
        private System.Windows.Forms.ColumnHeader colElapsed;
        private System.Windows.Forms.Label lblStepsTitle;
        private System.Windows.Forms.Panel panelPreview;
        private System.Windows.Forms.PictureBox pbPreview;
        private System.Windows.Forms.Label lblPreviewTitle;
        private System.Windows.Forms.Label lblStatus;
    }
}



