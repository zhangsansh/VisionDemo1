namespace VisionDemo1.Views.Pages
{
    partial class RecordListUC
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
            this.panelFilter = new System.Windows.Forms.Panel();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.chkOkOnly = new System.Windows.Forms.CheckBox();
            this.btnQuery = new System.Windows.Forms.Button();
            this.btnToday = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.panelSummary = new System.Windows.Forms.Panel();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblOkRate = new System.Windows.Forms.Label();
            this.lblAvgScore = new System.Windows.Forms.Label();
            this.lblAvgElapsed = new System.Windows.Forms.Label();
            this.lblProject = new System.Windows.Forms.Label();
            this.dgvRecords = new System.Windows.Forms.DataGridView();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colImage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStdDev = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEdge = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colWidth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colHeight = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colArea = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colElapsed = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colScore = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colResult = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelFilter.SuspendLayout();
            this.panelSummary.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).BeginInit();
            this.SuspendLayout();
            // 
            // panelFilter
            // 
            this.panelFilter.Controls.Add(this.lblFrom);
            this.panelFilter.Controls.Add(this.dtpFrom);
            this.panelFilter.Controls.Add(this.lblTo);
            this.panelFilter.Controls.Add(this.dtpTo);
            this.panelFilter.Controls.Add(this.chkOkOnly);
            this.panelFilter.Controls.Add(this.btnQuery);
            this.panelFilter.Controls.Add(this.btnToday);
            this.panelFilter.Controls.Add(this.btnExport);
            this.panelFilter.Controls.Add(this.btnClear);
            this.panelFilter.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelFilter.Location = new System.Drawing.Point(0, 0);
            this.panelFilter.Name = "panelFilter";
            this.panelFilter.Size = new System.Drawing.Size(1000, 46);
            this.panelFilter.TabIndex = 0;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(8, 14);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(35, 17);
            this.lblFrom.TabIndex = 0;
            this.lblFrom.Text = "起始";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(48, 10);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(128, 23);
            this.dtpFrom.TabIndex = 1;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(184, 14);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(35, 17);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "结束";
            // 
            // dtpTo
            // 
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(224, 10);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(128, 23);
            this.dtpTo.TabIndex = 3;
            // 
            // chkOkOnly
            // 
            this.chkOkOnly.AutoSize = true;
            this.chkOkOnly.Location = new System.Drawing.Point(366, 13);
            this.chkOkOnly.Name = "chkOkOnly";
            this.chkOkOnly.Size = new System.Drawing.Size(87, 21);
            this.chkOkOnly.TabIndex = 4;
            this.chkOkOnly.Text = "仅显示 OK";
            this.chkOkOnly.UseVisualStyleBackColor = true;
            // 
            // btnQuery
            // 
            this.btnQuery.Location = new System.Drawing.Point(462, 7);
            this.btnQuery.Name = "btnQuery";
            this.btnQuery.Size = new System.Drawing.Size(84, 30);
            this.btnQuery.TabIndex = 5;
            this.btnQuery.Text = "查询";
            this.btnQuery.UseVisualStyleBackColor = true;
            // 
            // btnToday
            // 
            this.btnToday.Location = new System.Drawing.Point(552, 7);
            this.btnToday.Name = "btnToday";
            this.btnToday.Size = new System.Drawing.Size(84, 30);
            this.btnToday.TabIndex = 6;
            this.btnToday.Text = "今日";
            this.btnToday.UseVisualStyleBackColor = true;
            // 
            // btnExport
            // 
            this.btnExport.Location = new System.Drawing.Point(642, 7);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(96, 30);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "导出 CSV";
            this.btnExport.UseVisualStyleBackColor = true;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(744, 7);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(96, 30);
            this.btnClear.TabIndex = 8;
            this.btnClear.Text = "清空记录";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // panelSummary
            // 
            this.panelSummary.Controls.Add(this.lblTotal);
            this.panelSummary.Controls.Add(this.lblOkRate);
            this.panelSummary.Controls.Add(this.lblAvgScore);
            this.panelSummary.Controls.Add(this.lblAvgElapsed);
            this.panelSummary.Controls.Add(this.lblProject);
            this.panelSummary.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelSummary.Location = new System.Drawing.Point(0, 46);
            this.panelSummary.Name = "panelSummary";
            this.panelSummary.Size = new System.Drawing.Size(1000, 64);
            this.panelSummary.TabIndex = 1;
            // 
            // lblProject
            // 
            this.lblProject.AutoSize = true;
            this.lblProject.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblProject.Location = new System.Drawing.Point(8, 8);
            this.lblProject.Name = "lblProject";
            this.lblProject.Size = new System.Drawing.Size(83, 17);
            this.lblProject.TabIndex = 0;
            this.lblProject.Text = "当前工程：无";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblTotal.Location = new System.Drawing.Point(8, 36);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(83, 17);
            this.lblTotal.TabIndex = 1;
            this.lblTotal.Text = "记录数：0";
            // 
            // lblOkRate
            // 
            this.lblOkRate.AutoSize = true;
            this.lblOkRate.ForeColor = System.Drawing.Color.SeaGreen;
            this.lblOkRate.Location = new System.Drawing.Point(160, 36);
            this.lblOkRate.Name = "lblOkRate";
            this.lblOkRate.Size = new System.Drawing.Size(70, 17);
            this.lblOkRate.TabIndex = 2;
            this.lblOkRate.Text = "合格率：0%";
            // 
            // lblAvgScore
            // 
            this.lblAvgScore.AutoSize = true;
            this.lblAvgScore.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblAvgScore.Location = new System.Drawing.Point(320, 36);
            this.lblAvgScore.Name = "lblAvgScore";
            this.lblAvgScore.Size = new System.Drawing.Size(83, 17);
            this.lblAvgScore.TabIndex = 3;
            this.lblAvgScore.Text = "平均评分：0";
            // 
            // lblAvgElapsed
            // 
            this.lblAvgElapsed.AutoSize = true;
            this.lblAvgElapsed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.lblAvgElapsed.Location = new System.Drawing.Point(480, 36);
            this.lblAvgElapsed.Name = "lblAvgElapsed";
            this.lblAvgElapsed.Size = new System.Drawing.Size(95, 17);
            this.lblAvgElapsed.TabIndex = 4;
            this.lblAvgElapsed.Text = "平均耗时：0ms";
            // 
            // dgvRecords
            // 
            this.dgvRecords.AllowUserToAddRows = false;
            this.dgvRecords.AllowUserToDeleteRows = false;
            this.dgvRecords.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRecords.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecords.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colTime,
            this.colImage,
            this.colStdDev,
            this.colEdge,
            this.colWidth,
            this.colHeight,
            this.colArea,
            this.colElapsed,
            this.colScore,
            this.colResult});
            this.dgvRecords.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvRecords.Location = new System.Drawing.Point(0, 110);
            this.dgvRecords.MultiSelect = false;
            this.dgvRecords.Name = "dgvRecords";
            this.dgvRecords.ReadOnly = true;
            this.dgvRecords.RowHeadersVisible = false;
            this.dgvRecords.RowTemplate.Height = 24;
            this.dgvRecords.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRecords.Size = new System.Drawing.Size(1000, 502);
            this.dgvRecords.TabIndex = 2;
            // 
            // colTime
            // 
            this.colTime.DataPropertyName = "TimeText";
            this.colTime.HeaderText = "检测时间";
            this.colTime.Name = "colTime";
            // 
            // colImage
            // 
            this.colImage.DataPropertyName = "ImageName";
            this.colImage.HeaderText = "图像";
            this.colImage.Name = "colImage";
            // 
            // colStdDev
            // 
            this.colStdDev.DataPropertyName = "StdDev";
            this.colStdDev.HeaderText = "对比度";
            this.colStdDev.Name = "colStdDev";
            // 
            // colEdge
            // 
            this.colEdge.DataPropertyName = "EdgeDensity";
            this.colEdge.HeaderText = "边缘密度%";
            this.colEdge.Name = "colEdge";
            // 
            // colWidth
            // 
            this.colWidth.DataPropertyName = "WidthMm";
            this.colWidth.HeaderText = "宽度mm";
            this.colWidth.Name = "colWidth";
            // 
            // colHeight
            // 
            this.colHeight.DataPropertyName = "LengthMm";
            this.colHeight.HeaderText = "高度mm";
            this.colHeight.Name = "colHeight";
            // 
            // colArea
            // 
            this.colArea.DataPropertyName = "AreaMm2";
            this.colArea.HeaderText = "面积mm²";
            this.colArea.Name = "colArea";
            // 
            // colElapsed
            // 
            this.colElapsed.DataPropertyName = "ElapsedMs";
            this.colElapsed.HeaderText = "耗时ms";
            this.colElapsed.Name = "colElapsed";
            // 
            // colScore
            // 
            this.colScore.DataPropertyName = "Score";
            this.colScore.HeaderText = "评分";
            this.colScore.Name = "colScore";
            // 
            // colResult
            // 
            this.colResult.DataPropertyName = "ResultText";
            this.colResult.HeaderText = "结果";
            this.colResult.Name = "colResult";
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 612);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1000, 28);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "就绪";
            // 
            // RecordListUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.dgvRecords);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panelSummary);
            this.Controls.Add(this.panelFilter);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "RecordListUC";
            this.Size = new System.Drawing.Size(1000, 640);
            this.panelFilter.ResumeLayout(false);
            this.panelFilter.PerformLayout();
            this.panelSummary.ResumeLayout(false);
            this.panelSummary.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecords)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelFilter;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.CheckBox chkOkOnly;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.Button btnToday;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Panel panelSummary;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblOkRate;
        private System.Windows.Forms.Label lblAvgScore;
        private System.Windows.Forms.Label lblAvgElapsed;
        private System.Windows.Forms.Label lblProject;
        private System.Windows.Forms.DataGridView dgvRecords;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStdDev;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEdge;
        private System.Windows.Forms.DataGridViewTextBoxColumn colWidth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colHeight;
        private System.Windows.Forms.DataGridViewTextBoxColumn colArea;
        private System.Windows.Forms.DataGridViewTextBoxColumn colElapsed;
        private System.Windows.Forms.DataGridViewTextBoxColumn colScore;
        private System.Windows.Forms.DataGridViewTextBoxColumn colResult;
        private System.Windows.Forms.Label lblStatus;
    }
}
