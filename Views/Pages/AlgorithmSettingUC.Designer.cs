namespace VisionDemo1.Views.Pages
{
    partial class AlgorithmSettingUC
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
            this.groupAlgo = new System.Windows.Forms.GroupBox();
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
            this.groupRun = new System.Windows.Forms.GroupBox();
            this.lblOperator = new System.Windows.Forms.Label();
            this.txtOperator = new System.Windows.Forms.TextBox();
            this.chkAutoSave = new System.Windows.Forms.CheckBox();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnApply = new System.Windows.Forms.Button();
            this.btnResetDefault = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.lblProject = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.groupAlgo.SuspendLayout();
            this.tlpParam.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBlur)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeLow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeHigh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScore)).BeginInit();
            this.groupRun.SuspendLayout();
            this.panelButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupAlgo
            // 
            this.groupAlgo.Controls.Add(this.tlpParam);
            this.groupAlgo.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupAlgo.Location = new System.Drawing.Point(8, 8);
            this.groupAlgo.Name = "groupAlgo";
            this.groupAlgo.Padding = new System.Windows.Forms.Padding(8);
            this.groupAlgo.Size = new System.Drawing.Size(984, 330);
            this.groupAlgo.TabIndex = 0;
            this.groupAlgo.TabStop = false;
            this.groupAlgo.Text = "算法参数（保存到当前工程）";
            // 
            // tlpParam
            // 
            this.tlpParam.ColumnCount = 4;
            this.tlpParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.tlpParam.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 180F));
            this.tlpParam.Controls.Add(this.lblThreshold, 0, 0);
            this.tlpParam.Controls.Add(this.nudThreshold, 1, 0);
            this.tlpParam.Controls.Add(this.lblBlur, 2, 0);
            this.tlpParam.Controls.Add(this.nudBlur, 3, 0);
            this.tlpParam.Controls.Add(this.lblEdgeLow, 0, 1);
            this.tlpParam.Controls.Add(this.nudEdgeLow, 1, 1);
            this.tlpParam.Controls.Add(this.lblEdgeHigh, 2, 1);
            this.tlpParam.Controls.Add(this.nudEdgeHigh, 3, 1);
            this.tlpParam.Controls.Add(this.lblMinArea, 0, 2);
            this.tlpParam.Controls.Add(this.nudMinArea, 1, 2);
            this.tlpParam.Controls.Add(this.lblPixel, 2, 2);
            this.tlpParam.Controls.Add(this.nudPixel, 3, 2);
            this.tlpParam.Controls.Add(this.lblScore, 0, 3);
            this.tlpParam.Controls.Add(this.nudScore, 1, 3);
            this.tlpParam.Controls.Add(this.chkAdaptive, 2, 3);
            this.tlpParam.Controls.Add(this.chkInvert, 3, 3);
            this.tlpParam.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpParam.Location = new System.Drawing.Point(8, 24);
            this.tlpParam.Name = "tlpParam";
            this.tlpParam.RowCount = 4;
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpParam.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 44F));
            this.tlpParam.Size = new System.Drawing.Size(968, 190);
            this.tlpParam.TabIndex = 0;
            // 
            // lblThreshold
            // 
            this.lblThreshold.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblThreshold.AutoSize = true;
            this.lblThreshold.Location = new System.Drawing.Point(3, 13);
            this.lblThreshold.Name = "lblThreshold";
            this.lblThreshold.Size = new System.Drawing.Size(59, 17);
            this.lblThreshold.TabIndex = 0;
            this.lblThreshold.Text = "二值阈值";
            // 
            // nudThreshold
            // 
            this.nudThreshold.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudThreshold.Location = new System.Drawing.Point(143, 10);
            this.nudThreshold.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.nudThreshold.Name = "nudThreshold";
            this.nudThreshold.Size = new System.Drawing.Size(140, 23);
            this.nudThreshold.TabIndex = 1;
            this.nudThreshold.Value = new decimal(new int[] { 128, 0, 0, 0 });
            // 
            // lblBlur
            // 
            this.lblBlur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblBlur.AutoSize = true;
            this.lblBlur.Location = new System.Drawing.Point(323, 13);
            this.lblBlur.Name = "lblBlur";
            this.lblBlur.Size = new System.Drawing.Size(83, 17);
            this.lblBlur.TabIndex = 2;
            this.lblBlur.Text = "滤波核(奇数)";
            // 
            // nudBlur
            // 
            this.nudBlur.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudBlur.Location = new System.Drawing.Point(463, 10);
            this.nudBlur.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            this.nudBlur.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudBlur.Name = "nudBlur";
            this.nudBlur.Size = new System.Drawing.Size(140, 23);
            this.nudBlur.TabIndex = 3;
            this.nudBlur.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblEdgeLow
            // 
            this.lblEdgeLow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEdgeLow.AutoSize = true;
            this.lblEdgeLow.Location = new System.Drawing.Point(3, 57);
            this.lblEdgeLow.Name = "lblEdgeLow";
            this.lblEdgeLow.Size = new System.Drawing.Size(83, 17);
            this.lblEdgeLow.TabIndex = 4;
            this.lblEdgeLow.Text = "Canny 低阈值";
            // 
            // nudEdgeLow
            // 
            this.nudEdgeLow.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudEdgeLow.Location = new System.Drawing.Point(143, 54);
            this.nudEdgeLow.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.nudEdgeLow.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudEdgeLow.Name = "nudEdgeLow";
            this.nudEdgeLow.Size = new System.Drawing.Size(140, 23);
            this.nudEdgeLow.TabIndex = 5;
            this.nudEdgeLow.Value = new decimal(new int[] { 50, 0, 0, 0 });
            // 
            // lblEdgeHigh
            // 
            this.lblEdgeHigh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblEdgeHigh.AutoSize = true;
            this.lblEdgeHigh.Location = new System.Drawing.Point(323, 57);
            this.lblEdgeHigh.Name = "lblEdgeHigh";
            this.lblEdgeHigh.Size = new System.Drawing.Size(83, 17);
            this.lblEdgeHigh.TabIndex = 6;
            this.lblEdgeHigh.Text = "Canny 高阈值";
            // 
            // nudEdgeHigh
            // 
            this.nudEdgeHigh.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudEdgeHigh.Location = new System.Drawing.Point(463, 54);
            this.nudEdgeHigh.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            this.nudEdgeHigh.Minimum = new decimal(new int[] { 2, 0, 0, 0 });
            this.nudEdgeHigh.Name = "nudEdgeHigh";
            this.nudEdgeHigh.Size = new System.Drawing.Size(140, 23);
            this.nudEdgeHigh.TabIndex = 7;
            this.nudEdgeHigh.Value = new decimal(new int[] { 150, 0, 0, 0 });
            // 
            // lblMinArea
            // 
            this.lblMinArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblMinArea.AutoSize = true;
            this.lblMinArea.Location = new System.Drawing.Point(3, 101);
            this.lblMinArea.Name = "lblMinArea";
            this.lblMinArea.Size = new System.Drawing.Size(95, 17);
            this.lblMinArea.TabIndex = 8;
            this.lblMinArea.Text = "最小轮廓面积";
            // 
            // nudMinArea
            // 
            this.nudMinArea.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudMinArea.DecimalPlaces = 1;
            this.nudMinArea.Location = new System.Drawing.Point(143, 98);
            this.nudMinArea.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudMinArea.Name = "nudMinArea";
            this.nudMinArea.Size = new System.Drawing.Size(140, 23);
            this.nudMinArea.TabIndex = 9;
            this.nudMinArea.Value = new decimal(new int[] { 120, 0, 0, 0 });
            // 
            // lblPixel
            // 
            this.lblPixel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPixel.AutoSize = true;
            this.lblPixel.Location = new System.Drawing.Point(323, 101);
            this.lblPixel.Name = "lblPixel";
            this.lblPixel.Size = new System.Drawing.Size(98, 17);
            this.lblPixel.TabIndex = 10;
            this.lblPixel.Text = "像素当量mm/px";
            // 
            // nudPixel
            // 
            this.nudPixel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudPixel.DecimalPlaces = 4;
            this.nudPixel.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            this.nudPixel.Location = new System.Drawing.Point(463, 98);
            this.nudPixel.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudPixel.Minimum = new decimal(new int[] { 1, 0, 0, 262144 });
            this.nudPixel.Name = "nudPixel";
            this.nudPixel.Size = new System.Drawing.Size(140, 23);
            this.nudPixel.TabIndex = 11;
            this.nudPixel.Value = new decimal(new int[] { 5, 0, 0, 131072 });
            // 
            // lblScore
            // 
            this.lblScore.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblScore.AutoSize = true;
            this.lblScore.Location = new System.Drawing.Point(3, 145);
            this.lblScore.Name = "lblScore";
            this.lblScore.Size = new System.Drawing.Size(83, 17);
            this.lblScore.TabIndex = 12;
            this.lblScore.Text = "OK 评分阈值";
            // 
            // nudScore
            // 
            this.nudScore.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudScore.DecimalPlaces = 1;
            this.nudScore.Location = new System.Drawing.Point(143, 142);
            this.nudScore.Name = "nudScore";
            this.nudScore.Size = new System.Drawing.Size(140, 23);
            this.nudScore.TabIndex = 13;
            this.nudScore.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // chkAdaptive
            // 
            this.chkAdaptive.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkAdaptive.AutoSize = true;
            this.chkAdaptive.Location = new System.Drawing.Point(323, 142);
            this.chkAdaptive.Name = "chkAdaptive";
            this.chkAdaptive.Size = new System.Drawing.Size(123, 21);
            this.chkAdaptive.TabIndex = 14;
            this.chkAdaptive.Text = "使用自适应阈值";
            this.chkAdaptive.UseVisualStyleBackColor = true;
            // 
            // chkInvert
            // 
            this.chkInvert.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.chkInvert.AutoSize = true;
            this.chkInvert.Location = new System.Drawing.Point(463, 142);
            this.chkInvert.Name = "chkInvert";
            this.chkInvert.Size = new System.Drawing.Size(111, 21);
            this.chkInvert.TabIndex = 15;
            this.chkInvert.Text = "二值化反相";
            this.chkInvert.UseVisualStyleBackColor = true;
            // 
            // groupRun
            // 
            this.groupRun.Controls.Add(this.lblOperator);
            this.groupRun.Controls.Add(this.txtOperator);
            this.groupRun.Controls.Add(this.chkAutoSave);
            this.groupRun.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupRun.Location = new System.Drawing.Point(8, 338);
            this.groupRun.Name = "groupRun";
            this.groupRun.Padding = new System.Windows.Forms.Padding(8);
            this.groupRun.Size = new System.Drawing.Size(984, 96);
            this.groupRun.TabIndex = 1;
            this.groupRun.TabStop = false;
            this.groupRun.Text = "运行配置（保存到本机）";
            // 
            // lblOperator
            // 
            this.lblOperator.AutoSize = true;
            this.lblOperator.Location = new System.Drawing.Point(16, 40);
            this.lblOperator.Name = "lblOperator";
            this.lblOperator.Size = new System.Drawing.Size(59, 17);
            this.lblOperator.TabIndex = 0;
            this.lblOperator.Text = "操作员";
            // 
            // txtOperator
            // 
            this.txtOperator.Location = new System.Drawing.Point(80, 36);
            this.txtOperator.Name = "txtOperator";
            this.txtOperator.Size = new System.Drawing.Size(180, 23);
            this.txtOperator.TabIndex = 1;
            // 
            // chkAutoSave
            // 
            this.chkAutoSave.AutoSize = true;
            this.chkAutoSave.Location = new System.Drawing.Point(290, 38);
            this.chkAutoSave.Name = "chkAutoSave";
            this.chkAutoSave.Size = new System.Drawing.Size(195, 21);
            this.chkAutoSave.TabIndex = 2;
            this.chkAutoSave.Text = "分析完成后自动写入检测记录";
            this.chkAutoSave.UseVisualStyleBackColor = true;
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnApply);
            this.panelButtons.Controls.Add(this.btnResetDefault);
            this.panelButtons.Controls.Add(this.btnReload);
            this.panelButtons.Controls.Add(this.lblProject);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelButtons.Location = new System.Drawing.Point(8, 434);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(984, 56);
            this.panelButtons.TabIndex = 2;
            // 
            // btnApply
            // 
            this.btnApply.Location = new System.Drawing.Point(8, 10);
            this.btnApply.Name = "btnApply";
            this.btnApply.Size = new System.Drawing.Size(130, 34);
            this.btnApply.TabIndex = 0;
            this.btnApply.Text = "应用并保存";
            this.btnApply.UseVisualStyleBackColor = true;
            // 
            // btnResetDefault
            // 
            this.btnResetDefault.Location = new System.Drawing.Point(146, 10);
            this.btnResetDefault.Name = "btnResetDefault";
            this.btnResetDefault.Size = new System.Drawing.Size(130, 34);
            this.btnResetDefault.TabIndex = 1;
            this.btnResetDefault.Text = "恢复默认";
            this.btnResetDefault.UseVisualStyleBackColor = true;
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(284, 10);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(130, 34);
            this.btnReload.TabIndex = 2;
            this.btnReload.Text = "重新载入";
            this.btnReload.UseVisualStyleBackColor = true;
            // 
            // lblProject
            // 
            this.lblProject.AutoSize = true;
            this.lblProject.ForeColor = System.Drawing.Color.DimGray;
            this.lblProject.Location = new System.Drawing.Point(440, 20);
            this.lblProject.Name = "lblProject";
            this.lblProject.Size = new System.Drawing.Size(83, 17);
            this.lblProject.TabIndex = 3;
            this.lblProject.Text = "当前工程：无";
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(8, 604);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(4, 4, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(984, 28);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "就绪";
            // 
            // AlgorithmSettingUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panelButtons);
            this.Controls.Add(this.groupRun);
            this.Controls.Add(this.groupAlgo);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "AlgorithmSettingUC";
            this.Padding = new System.Windows.Forms.Padding(8);
            this.Size = new System.Drawing.Size(1000, 640);
            this.groupAlgo.ResumeLayout(false);
            this.tlpParam.ResumeLayout(false);
            this.tlpParam.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudThreshold)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBlur)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeLow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudEdgeHigh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudMinArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudScore)).EndInit();
            this.groupRun.ResumeLayout(false);
            this.groupRun.PerformLayout();
            this.panelButtons.ResumeLayout(false);
            this.panelButtons.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupAlgo;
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
        private System.Windows.Forms.GroupBox groupRun;
        private System.Windows.Forms.Label lblOperator;
        private System.Windows.Forms.TextBox txtOperator;
        private System.Windows.Forms.CheckBox chkAutoSave;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnApply;
        private System.Windows.Forms.Button btnResetDefault;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.Label lblStatus;
    }
}
