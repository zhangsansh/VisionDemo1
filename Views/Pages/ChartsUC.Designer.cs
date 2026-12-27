namespace VisionDemo1.Views.Pages
{
    partial class ChartsUC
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.panelTop = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.tlpCharts = new System.Windows.Forms.TableLayoutPanel();
            this.chartHist = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartProfile = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartTrend = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.lblStatus = new System.Windows.Forms.Label();
            this.panelTop.SuspendLayout();
            this.tlpCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartHist)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartProfile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTrend)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.Controls.Add(this.lblHeader);
            this.panelTop.Controls.Add(this.btnRefresh);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1000, 40);
            this.panelTop.TabIndex = 0;
            // 
            // lblHeader
            // 
            this.lblHeader.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHeader.Location = new System.Drawing.Point(8, 8);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(880, 24);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "尚无分析数据";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRefresh.Location = new System.Drawing.Point(894, 4);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(98, 32);
            this.btnRefresh.TabIndex = 1;
            this.btnRefresh.Text = "刷新图表";
            this.btnRefresh.UseVisualStyleBackColor = true;
            // 
            // tlpCharts
            // 
            this.tlpCharts.ColumnCount = 2;
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tlpCharts.Controls.Add(this.chartHist, 0, 0);
            this.tlpCharts.Controls.Add(this.chartProfile, 0, 1);
            this.tlpCharts.Controls.Add(this.chartTrend, 1, 1);
            this.tlpCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tlpCharts.Location = new System.Drawing.Point(0, 40);
            this.tlpCharts.Name = "tlpCharts";
            this.tlpCharts.Padding = new System.Windows.Forms.Padding(6);
            this.tlpCharts.RowCount = 2;
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.tlpCharts.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.tlpCharts.SetColumnSpan(this.chartHist, 2);
            this.tlpCharts.Size = new System.Drawing.Size(1000, 572);
            this.tlpCharts.TabIndex = 1;
            // 
            // chartHist
            // 
            chartArea1.Name = "ChartArea1";
            this.chartHist.ChartAreas.Add(chartArea1);
            this.chartHist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartHist.Location = new System.Drawing.Point(9, 9);
            this.chartHist.Name = "chartHist";
            this.chartHist.Size = new System.Drawing.Size(982, 303);
            this.chartHist.TabIndex = 0;
            // 
            // chartProfile
            // 
            chartArea2.Name = "ChartArea1";
            this.chartProfile.ChartAreas.Add(chartArea2);
            this.chartProfile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartProfile.Location = new System.Drawing.Point(9, 318);
            this.chartProfile.Name = "chartProfile";
            this.chartProfile.Size = new System.Drawing.Size(488, 245);
            this.chartProfile.TabIndex = 1;
            // 
            // chartTrend
            // 
            chartArea3.Name = "ChartArea1";
            this.chartTrend.ChartAreas.Add(chartArea3);
            this.chartTrend.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartTrend.Location = new System.Drawing.Point(503, 318);
            this.chartTrend.Name = "chartTrend";
            this.chartTrend.Size = new System.Drawing.Size(488, 245);
            this.chartTrend.TabIndex = 2;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(0, 612);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(8, 4, 0, 0);
            this.lblStatus.Size = new System.Drawing.Size(1000, 28);
            this.lblStatus.TabIndex = 2;
            this.lblStatus.Text = "就绪";
            // 
            // ChartsUC
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tlpCharts);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.panelTop);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.Name = "ChartsUC";
            this.Size = new System.Drawing.Size(1000, 640);
            this.panelTop.ResumeLayout(false);
            this.tlpCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartHist)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartProfile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTrend)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.TableLayoutPanel tlpCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartHist;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartProfile;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTrend;
        private System.Windows.Forms.Label lblStatus;
    }
}
