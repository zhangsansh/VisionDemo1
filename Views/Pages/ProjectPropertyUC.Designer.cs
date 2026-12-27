namespace VisionDemo1.Views.Pages
{
    partial class ProjectPropertyUC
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
            this.groupInfo = new System.Windows.Forms.GroupBox();
            this.tlpInfo = new System.Windows.Forms.TableLayoutPanel();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.lblImage = new System.Windows.Forms.Label();
            this.panelImage = new System.Windows.Forms.Panel();
            this.txtImage = new System.Windows.Forms.TextBox();
            this.btnBrowseImage = new System.Windows.Forms.Button();
            this.lblPixel = new System.Windows.Forms.Label();
            this.nudPixel = new System.Windows.Forms.NumericUpDown();
            this.lblRemark = new System.Windows.Forms.Label();
            this.txtRemark = new System.Windows.Forms.TextBox();
            this.lblIdCaption = new System.Windows.Forms.Label();
            this.lblProjectId = new System.Windows.Forms.Label();
            this.panelButtons = new System.Windows.Forms.Panel();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnReload = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.groupRoi = new System.Windows.Forms.GroupBox();
            this.dgvRoi = new System.Windows.Forms.DataGridView();
            this.colRoiName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoiX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoiY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoiW = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoiH = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoiEnabled = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.panelRoiButtons = new System.Windows.Forms.Panel();
            this.btnAddRoi = new System.Windows.Forms.Button();
            this.btnRemoveRoi = new System.Windows.Forms.Button();
            this.groupInfo.SuspendLayout();
            this.tlpInfo.SuspendLayout();
            this.panelImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixel)).BeginInit();
            this.panelButtons.SuspendLayout();
            this.groupRoi.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoi)).BeginInit();
            this.panelRoiButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupInfo
            // 
            this.groupInfo.Controls.Add(this.tlpInfo);
            this.groupInfo.Controls.Add(this.panelButtons);
            this.groupInfo.Dock = System.Windows.Forms.DockStyle.Left;
            this.groupInfo.Location = new System.Drawing.Point(6, 6);
            this.groupInfo.Name = "groupInfo";
            this.groupInfo.Padding = new System.Windows.Forms.Padding(8);
            this.groupInfo.Size = new System.Drawing.Size(460, 522);
            this.groupInfo.TabIndex = 0;
            this.groupInfo.TabStop = false;
            this.groupInfo.Text = "工程信息";
            // 
            // tlpInfo
            // 
            this.tlpInfo.ColumnCount = 2;
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 110F));
            this.tlpInfo.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tlpInfo.Controls.Add(this.lblName, 0, 0);
            this.tlpInfo.Controls.Add(this.txtName, 1, 0);
            this.tlpInfo.Controls.Add(this.lblCode, 0, 1);
            this.tlpInfo.Controls.Add(this.txtCode, 1, 1);
            this.tlpInfo.Controls.Add(this.lblImage, 0, 2);
            this.tlpInfo.Controls.Add(this.panelImage, 1, 2);
            this.tlpInfo.Controls.Add(this.lblPixel, 0, 3);
            this.tlpInfo.Controls.Add(this.nudPixel, 1, 3);
            this.tlpInfo.Controls.Add(this.lblRemark, 0, 4);
            this.tlpInfo.Controls.Add(this.txtRemark, 1, 4);
            this.tlpInfo.Controls.Add(this.lblIdCaption, 0, 5);
            this.tlpInfo.Controls.Add(this.lblProjectId, 1, 5);
            this.tlpInfo.Dock = System.Windows.Forms.DockStyle.Top;
            this.tlpInfo.Location = new System.Drawing.Point(8, 24);
            this.tlpInfo.Name = "tlpInfo";
            this.tlpInfo.RowCount = 6;
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.tlpInfo.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tlpInfo.Size = new System.Drawing.Size(444, 300);
            this.tlpInfo.TabIndex = 0;
            // 
            // lblName
            // 
            this.lblName.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(3, 9);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(59, 17);
            this.lblName.TabIndex = 0;
            this.lblName.Text = "工程名称";
            // 
            // txtName
            // 
            this.txtName.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtName.Location = new System.Drawing.Point(113, 6);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(328, 23);
            this.txtName.TabIndex = 1;
            // 
            // lblCode
            // 
            this.lblCode.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblCode.AutoSize = true;
            this.lblCode.Location = new System.Drawing.Point(3, 45);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(59, 17);
            this.lblCode.TabIndex = 2;
            this.lblCode.Text = "工程编码";
            // 
            // txtCode
            // 
            this.txtCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.txtCode.Location = new System.Drawing.Point(113, 42);
            this.txtCode.Name = "txtCode";
            this.txtCode.Size = new System.Drawing.Size(328, 23);
            this.txtCode.TabIndex = 3;
            // 
            // lblImage
            // 
            this.lblImage.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblImage.AutoSize = true;
            this.lblImage.Location = new System.Drawing.Point(3, 81);
            this.lblImage.Name = "lblImage";
            this.lblImage.Size = new System.Drawing.Size(83, 17);
            this.lblImage.TabIndex = 4;
            this.lblImage.Text = "默认检测图像";
            // 
            // panelImage
            // 
            this.panelImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.panelImage.Controls.Add(this.txtImage);
            this.panelImage.Controls.Add(this.btnBrowseImage);
            this.panelImage.Location = new System.Drawing.Point(113, 76);
            this.panelImage.Name = "panelImage";
            this.panelImage.Size = new System.Drawing.Size(328, 28);
            this.panelImage.TabIndex = 5;
            // 
            // txtImage
            // 
            this.txtImage.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtImage.Location = new System.Drawing.Point(0, 0);
            this.txtImage.Name = "txtImage";
            this.txtImage.ReadOnly = true;
            this.txtImage.Size = new System.Drawing.Size(264, 23);
            this.txtImage.TabIndex = 0;
            // 
            // btnBrowseImage
            // 
            this.btnBrowseImage.Dock = System.Windows.Forms.DockStyle.Right;
            this.btnBrowseImage.Location = new System.Drawing.Point(264, 0);
            this.btnBrowseImage.Name = "btnBrowseImage";
            this.btnBrowseImage.Size = new System.Drawing.Size(64, 28);
            this.btnBrowseImage.TabIndex = 1;
            this.btnBrowseImage.Text = "浏览…";
            this.btnBrowseImage.UseVisualStyleBackColor = true;
            // 
            // lblPixel
            // 
            this.lblPixel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblPixel.AutoSize = true;
            this.lblPixel.Location = new System.Drawing.Point(3, 117);
            this.lblPixel.Name = "lblPixel";
            this.lblPixel.Size = new System.Drawing.Size(98, 17);
            this.lblPixel.TabIndex = 6;
            this.lblPixel.Text = "像素当量mm/px";
            // 
            // nudPixel
            // 
            this.nudPixel.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.nudPixel.DecimalPlaces = 4;
            this.nudPixel.Increment = new decimal(new int[] { 1, 0, 0, 262144 });
            this.nudPixel.Location = new System.Drawing.Point(113, 114);
            this.nudPixel.Maximum = new decimal(new int[] { 100, 0, 0, 0 });
            this.nudPixel.Minimum = new decimal(new int[] { 1, 0, 0, 262144 });
            this.nudPixel.Name = "nudPixel";
            this.nudPixel.Size = new System.Drawing.Size(120, 23);
            this.nudPixel.TabIndex = 7;
            this.nudPixel.Value = new decimal(new int[] { 5, 0, 0, 131072 });
            // 
            // lblRemark
            // 
            this.lblRemark.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblRemark.AutoSize = true;
            this.lblRemark.Location = new System.Drawing.Point(3, 159);
            this.lblRemark.Name = "lblRemark";
            this.lblRemark.Size = new System.Drawing.Size(31, 17);
            this.lblRemark.TabIndex = 8;
            this.lblRemark.Text = "备注";
            // 
            // txtRemark
            // 
            this.txtRemark.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtRemark.Location = new System.Drawing.Point(113, 147);
            this.txtRemark.Multiline = true;
            this.txtRemark.Name = "txtRemark";
            this.txtRemark.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtRemark.Size = new System.Drawing.Size(328, 114);
            this.txtRemark.TabIndex = 9;
            // 
            // lblIdCaption
            // 
            this.lblIdCaption.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblIdCaption.AutoSize = true;
            this.lblIdCaption.Location = new System.Drawing.Point(3, 279);
            this.lblIdCaption.Name = "lblIdCaption";
            this.lblIdCaption.Size = new System.Drawing.Size(51, 17);
            this.lblIdCaption.TabIndex = 10;
            this.lblIdCaption.Text = "工程 ID";
            // 
            // lblProjectId
            // 
            this.lblProjectId.Anchor = System.Windows.Forms.AnchorStyles.Left;
            this.lblProjectId.AutoSize = true;
            this.lblProjectId.Location = new System.Drawing.Point(113, 279);
            this.lblProjectId.Name = "lblProjectId";
            this.lblProjectId.Size = new System.Drawing.Size(14, 17);
            this.lblProjectId.TabIndex = 11;
            this.lblProjectId.Text = "-";
            // 
            // panelButtons
            // 
            this.panelButtons.Controls.Add(this.btnSave);
            this.panelButtons.Controls.Add(this.btnReload);
            this.panelButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelButtons.Location = new System.Drawing.Point(8, 464);
            this.panelButtons.Name = "panelButtons";
            this.panelButtons.Size = new System.Drawing.Size(444, 50);
            this.panelButtons.TabIndex = 1;
            // 
            // btnSave
            // 
            this.btnSave.Location = new System.Drawing.Point(0, 10);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(110, 32);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "保存工程";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // btnReload
            // 
            this.btnReload.Location = new System.Drawing.Point(118, 10);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(110, 32);
            this.btnReload.TabIndex = 1;
            this.btnReload.Text = "重新载入";
            this.btnReload.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(6, 528);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(4, 4, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(888, 28);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "就绪";
            // 
            // groupRoi
            // 
            this.groupRoi.Controls.Add(this.dgvRoi);
            this.groupRoi.Controls.Add(this.panelRoiButtons);
            this.groupRoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupRoi.Location = new System.Drawing.Point(466, 6);
            this.groupRoi.Name = "groupRoi";
            this.groupRoi.Padding = new System.Windows.Forms.Padding(8);
            this.groupRoi.Size = new System.Drawing.Size(428, 522);
            this.groupRoi.TabIndex = 2;
            this.groupRoi.TabStop = false;
            this.groupRoi.Text = "ROI 区域（分析时使用第一个启用项）";
            // 
            // dgvRoi
            // 
            this.dgvRoi.AllowUserToAddRows = false;
            this.dgvRoi.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRoi.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRoi.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colRoiName,
            this.colRoiX,
            this.colRoiY,
            this.colRoiW,
            this.colRoiH,
            this.colRoiEnabled});
            this.dgvRoi.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRoi.Location = new System.Drawing.Point(8, 24);
            this.dgvRoi.MultiSelect = false;
            this.dgvRoi.Name = "dgvRoi";
            this.dgvRoi.RowHeadersWidth = 24;
            this.dgvRoi.RowTemplate.Height = 25;
            this.dgvRoi.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRoi.Size = new System.Drawing.Size(412, 430);
            this.dgvRoi.TabIndex = 0;
            // 
            // colRoiName
            // 
            this.colRoiName.DataPropertyName = "Name";
            this.colRoiName.HeaderText = "名称";
            this.colRoiName.Name = "colRoiName";
            // 
            // colRoiX
            // 
            this.colRoiX.DataPropertyName = "X";
            this.colRoiX.HeaderText = "X";
            this.colRoiX.Name = "colRoiX";
            // 
            // colRoiY
            // 
            this.colRoiY.DataPropertyName = "Y";
            this.colRoiY.HeaderText = "Y";
            this.colRoiY.Name = "colRoiY";
            // 
            // colRoiW
            // 
            this.colRoiW.DataPropertyName = "Width";
            this.colRoiW.HeaderText = "宽度";
            this.colRoiW.Name = "colRoiW";
            // 
            // colRoiH
            // 
            this.colRoiH.DataPropertyName = "Height";
            this.colRoiH.HeaderText = "高度";
            this.colRoiH.Name = "colRoiH";
            // 
            // colRoiEnabled
            // 
            this.colRoiEnabled.DataPropertyName = "Enabled";
            this.colRoiEnabled.HeaderText = "启用";
            this.colRoiEnabled.Name = "colRoiEnabled";
            // 
            // panelRoiButtons
            // 
            this.panelRoiButtons.Controls.Add(this.btnAddRoi);
            this.panelRoiButtons.Controls.Add(this.btnRemoveRoi);
            this.panelRoiButtons.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.panelRoiButtons.Location = new System.Drawing.Point(8, 454);
            this.panelRoiButtons.Name = "panelRoiButtons";
            this.panelRoiButtons.Size = new System.Drawing.Size(412, 60);
            this.panelRoiButtons.TabIndex = 1;
            // 
            // btnAddRoi
            // 
            this.btnAddRoi.Location = new System.Drawing.Point(0, 12);
            this.btnAddRoi.Name = "btnAddRoi";
            this.btnAddRoi.Size = new System.Drawing.Size(96, 32);
            this.btnAddRoi.TabIndex = 0;
            this.btnAddRoi.Text = "添加 ROI";
            this.btnAddRoi.UseVisualStyleBackColor = true;
            // 
            // btnRemoveRoi
            // 
            this.btnRemoveRoi.Location = new System.Drawing.Point(104, 12);
            this.btnRemoveRoi.Name = "btnRemoveRoi";
            this.btnRemoveRoi.Size = new System.Drawing.Size(96, 32);
            this.btnRemoveRoi.TabIndex = 1;
            this.btnRemoveRoi.Text = "删除 ROI";
            this.btnRemoveRoi.UseVisualStyleBackColor = true;
            // 
            // ProjectPropertyUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupRoi);
            this.Controls.Add(this.groupInfo);
            this.Controls.Add(this.lblStatus);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "ProjectPropertyUC";
            this.Padding = new System.Windows.Forms.Padding(6);
            this.Size = new System.Drawing.Size(900, 562);
            this.groupInfo.ResumeLayout(false);
            this.tlpInfo.ResumeLayout(false);
            this.tlpInfo.PerformLayout();
            this.panelImage.ResumeLayout(false);
            this.panelImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPixel)).EndInit();
            this.panelButtons.ResumeLayout(false);
            this.groupRoi.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRoi)).EndInit();
            this.panelRoiButtons.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.GroupBox groupInfo;
        private System.Windows.Forms.TableLayoutPanel tlpInfo;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.Label lblImage;
        private System.Windows.Forms.Panel panelImage;
        private System.Windows.Forms.TextBox txtImage;
        private System.Windows.Forms.Button btnBrowseImage;
        private System.Windows.Forms.Label lblPixel;
        private System.Windows.Forms.NumericUpDown nudPixel;
        private System.Windows.Forms.Label lblRemark;
        private System.Windows.Forms.TextBox txtRemark;
        private System.Windows.Forms.Label lblIdCaption;
        private System.Windows.Forms.Label lblProjectId;
        private System.Windows.Forms.Panel panelButtons;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.GroupBox groupRoi;
        private System.Windows.Forms.DataGridView dgvRoi;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoiName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoiX;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoiY;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoiW;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoiH;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colRoiEnabled;
        private System.Windows.Forms.Panel panelRoiButtons;
        private System.Windows.Forms.Button btnAddRoi;
        private System.Windows.Forms.Button btnRemoveRoi;
    }
}
