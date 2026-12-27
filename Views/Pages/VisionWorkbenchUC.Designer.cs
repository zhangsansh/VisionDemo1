namespace VisionDemo1.Views.Pages
{
    partial class VisionWorkbenchUC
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
            this.components = new System.ComponentModel.Container();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnRun = new System.Windows.Forms.Button();
            this.btnRunChain = new System.Windows.Forms.Button();
            this.btnRunTool = new System.Windows.Forms.Button();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnArrange = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnDemo = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblSummary = new System.Windows.Forms.Label();
            this.lblWorkbench = new System.Windows.Forms.Label();
            this.splitMain = new System.Windows.Forms.SplitContainer();
            this.splitLeft = new System.Windows.Forms.SplitContainer();
            this.lstPalette = new System.Windows.Forms.ListBox();
            this.lblPaletteTitle = new System.Windows.Forms.Label();
            this.panelProps = new System.Windows.Forms.Panel();
            this.lblPropertyTitle = new System.Windows.Forms.Label();
            this.splitRight = new System.Windows.Forms.SplitContainer();
            this.flowCanvas = new VisionDemo1.Views.Controls.FlowCanvas();
            this.lblCanvasTitle = new System.Windows.Forms.Label();
            this.panelImageHost = new System.Windows.Forms.Panel();
            this.imageViewer = new VisionDemo1.Views.Controls.ImageViewer();
            this.panelImageTop = new System.Windows.Forms.Panel();
            this.lblZoom = new System.Windows.Forms.Label();
            this.lblImageTitle = new System.Windows.Forms.Label();
            this.lblPixel = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitMain)).BeginInit();
            this.splitMain.Panel1.SuspendLayout();
            this.splitMain.Panel2.SuspendLayout();
            this.splitMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitLeft)).BeginInit();
            this.splitLeft.Panel1.SuspendLayout();
            this.splitLeft.Panel2.SuspendLayout();
            this.splitLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitRight)).BeginInit();
            this.splitRight.Panel1.SuspendLayout();
            this.splitRight.Panel2.SuspendLayout();
            this.splitRight.SuspendLayout();
            this.panelImageHost.SuspendLayout();
            this.panelImageTop.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.panelTop.Controls.Add(this.lblSummary);
            this.panelTop.Controls.Add(this.btnClear);
            this.panelTop.Controls.Add(this.btnDemo);
            this.panelTop.Controls.Add(this.btnSave);
            this.panelTop.Controls.Add(this.btnRunTool);
            this.panelTop.Controls.Add(this.btnConnect);
            this.panelTop.Controls.Add(this.btnArrange);
            this.panelTop.Controls.Add(this.btnRunChain);
            this.panelTop.Controls.Add(this.btnRun);
            this.panelTop.Controls.Add(this.lblWorkbench);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1200, 44);
            this.panelTop.TabIndex = 0;
            // 
            // lblWorkbench
            // 
            this.lblWorkbench.AutoSize = true;
            this.lblWorkbench.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblWorkbench.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(48)))), ((int)(((byte)(55)))));
            this.lblWorkbench.Location = new System.Drawing.Point(8, 12);
            this.lblWorkbench.Name = "lblWorkbench";
            this.lblWorkbench.Size = new System.Drawing.Size(79, 19);
            this.lblWorkbench.TabIndex = 0;
            this.lblWorkbench.Text = "视觉工作台";
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(120)))), ((int)(((byte)(200)))));
            this.btnRun.FlatAppearance.BorderSize = 0;
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.ForeColor = System.Drawing.Color.White;
            this.btnRun.Location = new System.Drawing.Point(104, 7);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(112, 30);
            this.btnRun.TabIndex = 1;
            this.btnRun.Text = "运行整个工程";
            this.btnRun.UseVisualStyleBackColor = false;
            // 
            // btnRunChain
            // 
            this.btnRunChain.Location = new System.Drawing.Point(220, 7);
            this.btnRunChain.Name = "btnRunChain";
            this.btnRunChain.Size = new System.Drawing.Size(104, 30);
            this.btnRunChain.TabIndex = 2;
            this.btnRunChain.Text = "运行单个流程";
            this.btnRunChain.UseVisualStyleBackColor = true;
            // 
            // btnRunTool
            // 
            this.btnRunTool.Location = new System.Drawing.Point(328, 7);
            this.btnRunTool.Name = "btnRunTool";
            this.btnRunTool.Size = new System.Drawing.Size(104, 30);
            this.btnRunTool.TabIndex = 3;
            this.btnRunTool.Text = "运行选中工具";
            this.btnRunTool.UseVisualStyleBackColor = true;
            // 
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(436, 7);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(86, 30);
            this.btnConnect.TabIndex = 4;
            this.btnConnect.Text = "连线工具";
            this.btnConnect.UseVisualStyleBackColor = true;
            // 
            // btnArrange
            // 
            this.btnArrange.Location = new System.Drawing.Point(526, 7);
            this.btnArrange.Name = "btnArrange";
            this.btnArrange.Size = new System.Drawing.Size(86, 30);
            this.btnArrange.TabIndex = 5;
            this.btnArrange.Text = "纵向排列";
            this.btnArrange.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(616, 7);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(80, 30);
            this.btnSave.TabIndex = 6;
            this.btnSave.Text = "保存工程";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnDemo
            // 
            this.btnDemo.Location = new System.Drawing.Point(700, 7);
            this.btnDemo.Name = "btnDemo";
            this.btnDemo.Size = new System.Drawing.Size(76, 30);
            this.btnDemo.TabIndex = 7;
            this.btnDemo.Text = "示例流程";
            this.btnDemo.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(780, 7);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(60, 30);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "清空";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // lblSummary
            // 
            this.lblSummary.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblSummary.ForeColor = System.Drawing.Color.DimGray;
            this.lblSummary.Location = new System.Drawing.Point(846, 13);
            this.lblSummary.Name = "lblSummary";
            this.lblSummary.Size = new System.Drawing.Size(346, 20);
            this.lblSummary.TabIndex = 9;
            this.lblSummary.Text = "节点 0 个 · 连线 0 条";
            this.lblSummary.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // splitMain
            // 
            this.splitMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitMain.Location = new System.Drawing.Point(0, 44);
            this.splitMain.Name = "splitMain";
            // 
            // splitMain.Panel1
            // 
            this.splitMain.Panel1.Controls.Add(this.splitLeft);
            this.splitMain.Panel1MinSize = 250;
            // 
            // splitMain.Panel2
            // 
            this.splitMain.Panel2.Controls.Add(this.splitRight);
            this.splitMain.Panel2MinSize = 420;
            this.splitMain.Size = new System.Drawing.Size(1200, 588);
            this.splitMain.SplitterDistance = 296;
            this.splitMain.TabIndex = 1;
            // 
            // splitLeft
            // 
            this.splitLeft.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitLeft.Location = new System.Drawing.Point(0, 0);
            this.splitLeft.Name = "splitLeft";
            this.splitLeft.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitLeft.Panel1
            // 
            this.splitLeft.Panel1.Controls.Add(this.lstPalette);
            this.splitLeft.Panel1.Controls.Add(this.lblPaletteTitle);
            this.splitLeft.Panel1.Padding = new System.Windows.Forms.Padding(4, 0, 4, 0);
            // 
            // splitLeft.Panel2
            // 
            this.splitLeft.Panel2.Controls.Add(this.panelProps);
            this.splitLeft.Panel2.Controls.Add(this.lblPropertyTitle);
            this.splitLeft.Panel2.Padding = new System.Windows.Forms.Padding(4, 0, 4, 4);
            this.splitLeft.Panel2MinSize = 180;
            this.splitLeft.Size = new System.Drawing.Size(296, 588);
            this.splitLeft.SplitterDistance = 246;
            this.splitLeft.TabIndex = 0;
            // 
            // lblPaletteTitle
            // 
            this.lblPaletteTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPaletteTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPaletteTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(64)))), ((int)(((byte)(72)))));
            this.lblPaletteTitle.Location = new System.Drawing.Point(4, 0);
            this.lblPaletteTitle.Name = "lblPaletteTitle";
            this.lblPaletteTitle.Size = new System.Drawing.Size(288, 26);
            this.lblPaletteTitle.TabIndex = 0;
            this.lblPaletteTitle.Text = "视觉工具（按住所选拖到画布）";
            this.lblPaletteTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lstPalette
            // 
            this.lstPalette.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstPalette.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lstPalette.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lstPalette.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.lstPalette.FormattingEnabled = true;
            this.lstPalette.ItemHeight = 40;
            this.lstPalette.Location = new System.Drawing.Point(4, 26);
            this.lstPalette.Name = "lstPalette";
            this.lstPalette.Size = new System.Drawing.Size(288, 220);
            this.lstPalette.TabIndex = 1;
            // 
            // lblPropertyTitle
            // 
            this.lblPropertyTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblPropertyTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPropertyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(64)))), ((int)(((byte)(72)))));
            this.lblPropertyTitle.Location = new System.Drawing.Point(4, 0);
            this.lblPropertyTitle.Name = "lblPropertyTitle";
            this.lblPropertyTitle.Size = new System.Drawing.Size(288, 26);
            this.lblPropertyTitle.TabIndex = 0;
            this.lblPropertyTitle.Text = "工具属性（选中节点后自动加载）";
            this.lblPropertyTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panelProps
            // 
            this.panelProps.AutoScroll = true;
            this.panelProps.BackColor = System.Drawing.Color.White;
            this.panelProps.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelProps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelProps.Location = new System.Drawing.Point(4, 26);
            this.panelProps.Name = "panelProps";
            this.panelProps.Size = new System.Drawing.Size(288, 312);
            this.panelProps.TabIndex = 1;
            // 
            // splitRight
            // 
            this.splitRight.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitRight.Location = new System.Drawing.Point(0, 0);
            this.splitRight.Name = "splitRight";
            // 
            // splitRight.Panel1
            // 
            this.splitRight.Panel1.Controls.Add(this.flowCanvas);
            this.splitRight.Panel1.Controls.Add(this.lblCanvasTitle);
            this.splitRight.Panel1.Padding = new System.Windows.Forms.Padding(4);
            // 
            // splitRight.Panel2
            // 
            this.splitRight.Panel2.Controls.Add(this.panelImageHost);
            this.splitRight.Panel2MinSize = 340;
            this.splitRight.Size = new System.Drawing.Size(900, 588);
            this.splitRight.SplitterDistance = 456;
            this.splitRight.TabIndex = 0;
            // 
            // lblCanvasTitle
            // 
            this.lblCanvasTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblCanvasTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCanvasTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(64)))), ((int)(((byte)(72)))));
            this.lblCanvasTitle.Location = new System.Drawing.Point(4, 4);
            this.lblCanvasTitle.Name = "lblCanvasTitle";
            this.lblCanvasTitle.Size = new System.Drawing.Size(448, 26);
            this.lblCanvasTitle.TabIndex = 0;
            this.lblCanvasTitle.Text = "流程画布（从上到下 · 端口拖线 / 连线工具 · 绿成功 红失败）";
            this.lblCanvasTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowCanvas
            // 
            this.flowCanvas.AllowDrop = true;
            this.flowCanvas.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(251)))));
            this.flowCanvas.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCanvas.Location = new System.Drawing.Point(4, 30);
            this.flowCanvas.Name = "flowCanvas";
            this.flowCanvas.Size = new System.Drawing.Size(448, 554);
            this.flowCanvas.TabIndex = 1;
            this.flowCanvas.Text = "flowCanvas";
            // 
            // panelImageHost
            // 
            this.panelImageHost.Controls.Add(this.imageViewer);
            this.panelImageHost.Controls.Add(this.lblPixel);
            this.panelImageHost.Controls.Add(this.panelImageTop);
            this.panelImageHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelImageHost.Location = new System.Drawing.Point(0, 0);
            this.panelImageHost.Name = "panelImageHost";
            this.panelImageHost.Padding = new System.Windows.Forms.Padding(4);
            this.panelImageHost.Size = new System.Drawing.Size(440, 588);
            this.panelImageHost.TabIndex = 0;
            // 
            // panelImageTop
            // 
            this.panelImageTop.Controls.Add(this.lblZoom);
            this.panelImageTop.Controls.Add(this.lblImageTitle);
            this.panelImageTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelImageTop.Location = new System.Drawing.Point(4, 4);
            this.panelImageTop.Name = "panelImageTop";
            this.panelImageTop.Size = new System.Drawing.Size(432, 28);
            this.panelImageTop.TabIndex = 0;
            // 
            // lblImageTitle
            // 
            this.lblImageTitle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lblImageTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblImageTitle.Location = new System.Drawing.Point(0, 0);
            this.lblImageTitle.Name = "lblImageTitle";
            this.lblImageTitle.Size = new System.Drawing.Size(300, 28);
            this.lblImageTitle.TabIndex = 0;
            this.lblImageTitle.Text = "分析结果（右键：适应窗口 / 像素 / 拖动 / 编辑）";
            this.lblImageTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblZoom
            // 
            this.lblZoom.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblZoom.ForeColor = System.Drawing.Color.DimGray;
            this.lblZoom.Location = new System.Drawing.Point(312, 0);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(120, 28);
            this.lblZoom.TabIndex = 1;
            this.lblZoom.Text = "缩放 100%";
            this.lblZoom.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // imageViewer
            // 
            this.imageViewer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(40)))), ((int)(((byte)(44)))));
            this.imageViewer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.imageViewer.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.imageViewer.Location = new System.Drawing.Point(4, 32);
            this.imageViewer.Name = "imageViewer";
            this.imageViewer.Size = new System.Drawing.Size(432, 528);
            this.imageViewer.TabIndex = 1;
            this.imageViewer.Text = "imageViewer";
            // 
            // lblPixel
            // 
            this.lblPixel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblPixel.ForeColor = System.Drawing.Color.DimGray;
            this.lblPixel.Location = new System.Drawing.Point(4, 560);
            this.lblPixel.Name = "lblPixel";
            this.lblPixel.Size = new System.Drawing.Size(432, 24);
            this.lblPixel.TabIndex = 2;
            this.lblPixel.Text = "像素：—";
            this.lblPixel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblStatus
            // 
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(248)))), ((int)(((byte)(250)))));
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(74)))), ((int)(((byte)(82)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 632);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            this.lblStatus.Size = new System.Drawing.Size(1200, 26);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "就绪";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VisionWorkbenchUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.splitMain);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "VisionWorkbenchUC";
            this.Size = new System.Drawing.Size(1200, 658);
            this.panelTop.ResumeLayout(false);
            this.panelTop.PerformLayout();
            this.splitMain.Panel1.ResumeLayout(false);
            this.splitMain.Panel2.ResumeLayout(false);
            this.splitMain.EndInit();
            this.splitMain.ResumeLayout(false);
            this.splitLeft.Panel1.ResumeLayout(false);
            this.splitLeft.Panel2.ResumeLayout(false);
            this.splitLeft.EndInit();
            this.splitLeft.ResumeLayout(false);
            this.splitRight.Panel1.ResumeLayout(false);
            this.splitRight.Panel2.ResumeLayout(false);
            this.splitRight.EndInit();
            this.splitRight.ResumeLayout(false);
            this.panelImageHost.ResumeLayout(false);
            this.panelImageTop.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblWorkbench;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnRunChain;
        private System.Windows.Forms.Button btnRunTool;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnArrange;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnDemo;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSummary;
        private System.Windows.Forms.SplitContainer splitMain;
        private System.Windows.Forms.SplitContainer splitLeft;
        private System.Windows.Forms.Label lblPaletteTitle;
        private System.Windows.Forms.ListBox lstPalette;
        private System.Windows.Forms.Label lblPropertyTitle;
        private System.Windows.Forms.Panel panelProps;
        private System.Windows.Forms.SplitContainer splitRight;
        private System.Windows.Forms.Label lblCanvasTitle;
        private VisionDemo1.Views.Controls.FlowCanvas flowCanvas;
        private System.Windows.Forms.Panel panelImageHost;
        private System.Windows.Forms.Panel panelImageTop;
        private System.Windows.Forms.Label lblImageTitle;
        private System.Windows.Forms.Label lblZoom;
        private VisionDemo1.Views.Controls.ImageViewer imageViewer;
        private System.Windows.Forms.Label lblPixel;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}
