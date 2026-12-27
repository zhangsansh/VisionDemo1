namespace VisionDemo1.Views.Pages
{
    partial class ApplicationWizardUC
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Panel panelRoot;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblStepHeader;
        private System.Windows.Forms.SplitContainer splitWizard;
        private System.Windows.Forms.Panel panelSteps;
        private System.Windows.Forms.Label lblStepsTitle;
        private System.Windows.Forms.ListBox listSteps;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel panelBottom;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Button btnGenerate;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panelRoot = new System.Windows.Forms.Panel();
            this.splitWizard = new System.Windows.Forms.SplitContainer();
            this.panelSteps = new System.Windows.Forms.Panel();
            this.listSteps = new System.Windows.Forms.ListBox();
            this.lblStepsTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();
            this.panelBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.btnNext = new System.Windows.Forms.Button();
            this.btnBack = new System.Windows.Forms.Button();
            this.lblStepHeader = new System.Windows.Forms.Label();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitWizard)).BeginInit();
            this.splitWizard.Panel1.SuspendLayout();
            this.splitWizard.Panel2.SuspendLayout();
            this.splitWizard.SuspendLayout();
            this.panelRoot.SuspendLayout();
            this.panelSteps.SuspendLayout();
            this.panelBottom.SuspendLayout();
            this.SuspendLayout();
            //
            // panelRoot
            //
            this.panelRoot.BackColor = System.Drawing.Color.White;
            this.panelRoot.Controls.Add(this.splitWizard);
            this.panelRoot.Controls.Add(this.panelBottom);
            this.panelRoot.Controls.Add(this.lblStepHeader);
            this.panelRoot.Controls.Add(this.lblHint);
            this.panelRoot.Controls.Add(this.lblTitle);
            this.panelRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelRoot.Location = new System.Drawing.Point(0, 0);
            this.panelRoot.Name = "panelRoot";
            this.panelRoot.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.panelRoot.Size = new System.Drawing.Size(940, 640);
            this.panelRoot.TabIndex = 0;
            //
            // lblTitle
            //
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(38)))), ((int)(((byte)(46)))));
            this.lblTitle.Location = new System.Drawing.Point(16, 12);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(908, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "应用向导（Application Wizard）";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblHint
            //
            this.lblHint.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblHint.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.lblHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblHint.Location = new System.Drawing.Point(16, 50);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(908, 22);
            this.lblHint.TabIndex = 1;
            this.lblHint.Text = "分步生成一个可直接运行的视觉应用：图像源 → 工具与区域 → 参数 → 判定规则 → 输出 → 完成。";
            //
            // lblStepHeader
            //
            this.lblStepHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStepHeader.Font = new System.Drawing.Font("Microsoft YaHei UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStepHeader.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(90)))), ((int)(((byte)(150)))));
            this.lblStepHeader.Location = new System.Drawing.Point(16, 72);
            this.lblStepHeader.Name = "lblStepHeader";
            this.lblStepHeader.Size = new System.Drawing.Size(908, 28);
            this.lblStepHeader.TabIndex = 2;
            this.lblStepHeader.Text = "第 1/6 步 · 图像源";
            //
            // splitWizard
            //
            this.splitWizard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitWizard.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitWizard.IsSplitterFixed = true;
            this.splitWizard.Location = new System.Drawing.Point(16, 100);
            this.splitWizard.Name = "splitWizard";
            //
            // splitWizard.Panel1
            //
            this.splitWizard.Panel1.Controls.Add(this.panelSteps);
            this.splitWizard.Panel1MinSize = 160;
            //
            // splitWizard.Panel2
            //
            this.splitWizard.Panel2.Controls.Add(this.panelContent);
            this.splitWizard.Size = new System.Drawing.Size(908, 470);
            this.splitWizard.SplitterDistance = 178;
            this.splitWizard.TabIndex = 3;
            //
            // panelSteps
            //
            this.panelSteps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(247)))), ((int)(((byte)(249)))));
            this.panelSteps.Controls.Add(this.listSteps);
            this.panelSteps.Controls.Add(this.lblStepsTitle);
            this.panelSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelSteps.Location = new System.Drawing.Point(0, 0);
            this.panelSteps.Name = "panelSteps";
            this.panelSteps.Padding = new System.Windows.Forms.Padding(6);
            this.panelSteps.Size = new System.Drawing.Size(178, 470);
            this.panelSteps.TabIndex = 0;
            //
            // lblStepsTitle
            //
            this.lblStepsTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStepsTitle.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.lblStepsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(96)))), ((int)(((byte)(108)))));
            this.lblStepsTitle.Location = new System.Drawing.Point(6, 6);
            this.lblStepsTitle.Name = "lblStepsTitle";
            this.lblStepsTitle.Size = new System.Drawing.Size(166, 22);
            this.lblStepsTitle.TabIndex = 0;
            this.lblStepsTitle.Text = "步骤";
            //
            // listSteps
            //
            this.listSteps.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.listSteps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listSteps.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.listSteps.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.listSteps.FormattingEnabled = true;
            this.listSteps.ItemHeight = 34;
            this.listSteps.Location = new System.Drawing.Point(6, 28);
            this.listSteps.Name = "listSteps";
            this.listSteps.Size = new System.Drawing.Size(166, 436);
            this.listSteps.TabIndex = 1;
            //
            // panelContent
            //
            this.panelContent.AutoScroll = true;
            this.panelContent.BackColor = System.Drawing.Color.White;
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 0);
            this.panelContent.Name = "panelContent";
            this.panelContent.Padding = new System.Windows.Forms.Padding(14, 8, 14, 8);
            this.panelContent.Size = new System.Drawing.Size(726, 470);
            this.panelContent.TabIndex = 0;
            //
            // panelBottom
            //
            this.panelBottom.Controls.Add(this.lblStatus);
            this.panelBottom.Controls.Add(this.btnGenerate);
            this.panelBottom.Controls.Add(this.btnNext);
            this.panelBottom.Controls.Add(this.btnBack);
            this.panelBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelBottom.Location = new System.Drawing.Point(16, 570);
            this.panelBottom.Name = "panelBottom";
            this.panelBottom.Size = new System.Drawing.Size(908, 58);
            this.panelBottom.TabIndex = 4;
            //
            // lblStatus
            //
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Microsoft YaHei UI", 8.5F);
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(90)))), ((int)(((byte)(96)))), ((int)(((byte)(108)))));
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(0, 0, 300, 0);
            this.lblStatus.Size = new System.Drawing.Size(908, 58);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "第 1 步：先选一张检测图像。";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnGenerate
            //
            this.btnGenerate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnGenerate.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.btnGenerate.Location = new System.Drawing.Point(772, 12);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(124, 32);
            this.btnGenerate.TabIndex = 3;
            this.btnGenerate.Text = "生成并打开";
            this.btnGenerate.UseVisualStyleBackColor = true;
            //
            // btnNext
            //
            this.btnNext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnNext.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.btnNext.Location = new System.Drawing.Point(660, 12);
            this.btnNext.Name = "btnNext";
            this.btnNext.Size = new System.Drawing.Size(100, 32);
            this.btnNext.TabIndex = 2;
            this.btnNext.Text = "下一步 →";
            this.btnNext.UseVisualStyleBackColor = true;
            //
            // btnBack
            //
            this.btnBack.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnBack.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.btnBack.Location = new System.Drawing.Point(560, 12);
            this.btnBack.Name = "btnBack";
            this.btnBack.Size = new System.Drawing.Size(90, 32);
            this.btnBack.TabIndex = 1;
            this.btnBack.Text = "← 上一步";
            this.btnBack.UseVisualStyleBackColor = true;
            //
            // ApplicationWizardUC
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panelRoot);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "ApplicationWizardUC";
            this.Size = new System.Drawing.Size(940, 640);
            this.splitWizard.Panel1.ResumeLayout(false);
            this.splitWizard.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitWizard)).EndInit();
            this.splitWizard.ResumeLayout(false);
            this.panelRoot.ResumeLayout(false);
            this.panelSteps.ResumeLayout(false);
            this.panelBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}
