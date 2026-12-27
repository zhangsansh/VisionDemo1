namespace VisionDemo1.Views
{
    partial class MainForm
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.tsmiFile = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiNew = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiImport = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiSave = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSaveAs = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiExit = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPages = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiProjectList = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiProjectProperty = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiAnalysis = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiCharts = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiRecords = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiLogs = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.tsmiAlgorithm = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiHelp = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiAbout = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.tsbNew = new System.Windows.Forms.ToolStripButton();
            this.tsbOpen = new System.Windows.Forms.ToolStripButton();
            this.tsbSave = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbProjectList = new System.Windows.Forms.ToolStripButton();
            this.tsbProjectProperty = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAnalysis = new System.Windows.Forms.ToolStripButton();
            this.tsbCharts = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbRecords = new System.Windows.Forms.ToolStripButton();
            this.tsbLogs = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAlgorithm = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.tsbAbout = new System.Windows.Forms.ToolStripButton();
            this.panelContent = new System.Windows.Forms.Panel();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.tsslStatus = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslProject = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslClock = new System.Windows.Forms.ToolStripStatusLabel();
            this.timerClock = new System.Windows.Forms.Timer(this.components);
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiFile,
            this.tsmiPages,
            this.tsmiHelp});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1380, 25);
            this.menuStrip1.TabIndex = 0;
            // 
            // tsmiFile
            // 
            this.tsmiFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiNew,
            this.tsmiOpen,
            this.tsmiImport,
            this.toolStripSeparator1,
            this.tsmiSave,
            this.tsmiSaveAs,
            this.toolStripSeparator2,
            this.tsmiExit});
            this.tsmiFile.Name = "tsmiFile";
            this.tsmiFile.Size = new System.Drawing.Size(44, 21);
            this.tsmiFile.Text = "文件";
            // 
            // tsmiNew
            // 
            this.tsmiNew.Name = "tsmiNew";
            this.tsmiNew.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.tsmiNew.Size = new System.Drawing.Size(208, 22);
            this.tsmiNew.Text = "新建工程";
            // 
            // tsmiOpen
            // 
            this.tsmiOpen.Name = "tsmiOpen";
            this.tsmiOpen.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.tsmiOpen.Size = new System.Drawing.Size(208, 22);
            this.tsmiOpen.Text = "打开工程";
            // 
            // tsmiImport
            // 
            this.tsmiImport.Name = "tsmiImport";
            this.tsmiImport.Size = new System.Drawing.Size(208, 22);
            this.tsmiImport.Text = "导入工程（外部 *.vprj）";
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(205, 6);
            // 
            // tsmiSave
            // 
            this.tsmiSave.Name = "tsmiSave";
            this.tsmiSave.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.tsmiSave.Size = new System.Drawing.Size(208, 22);
            this.tsmiSave.Text = "保存工程";
            // 
            // tsmiSaveAs
            // 
            this.tsmiSaveAs.Name = "tsmiSaveAs";
            this.tsmiSaveAs.Size = new System.Drawing.Size(208, 22);
            this.tsmiSaveAs.Text = "工程另存为";
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(205, 6);
            // 
            // tsmiExit
            // 
            this.tsmiExit.Name = "tsmiExit";
            this.tsmiExit.Size = new System.Drawing.Size(208, 22);
            this.tsmiExit.Text = "退出";
            // 
            // tsmiPages
            // 
            this.tsmiPages.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiProjectList,
            this.tsmiProjectProperty,
            this.toolStripSeparator6,
            this.tsmiAnalysis,
            this.tsmiCharts,
            this.toolStripSeparator7,
            this.tsmiRecords,
            this.tsmiLogs,
            this.toolStripSeparator8,
            this.tsmiAlgorithm});
            this.tsmiPages.Name = "tsmiPages";
            this.tsmiPages.Size = new System.Drawing.Size(44, 21);
            this.tsmiPages.Text = "功能页面";
            // 
            // tsmiProjectList
            // 
            this.tsmiProjectList.Name = "tsmiProjectList";
            this.tsmiProjectList.Size = new System.Drawing.Size(184, 22);
            this.tsmiProjectList.Text = "工程列表";
            // 
            // tsmiProjectProperty
            // 
            this.tsmiProjectProperty.Name = "tsmiProjectProperty";
            this.tsmiProjectProperty.Size = new System.Drawing.Size(184, 22);
            this.tsmiProjectProperty.Text = "工程属性";
            // 
            // toolStripSeparator6
            // 
            this.toolStripSeparator6.Name = "toolStripSeparator6";
            this.toolStripSeparator6.Size = new System.Drawing.Size(181, 6);
            // 
            // tsmiAnalysis
            // 
            this.tsmiAnalysis.Name = "tsmiAnalysis";
            this.tsmiAnalysis.Size = new System.Drawing.Size(184, 22);
            this.tsmiAnalysis.Text = "图像处理与测量";
            // 
            // tsmiCharts
            // 
            this.tsmiCharts.Name = "tsmiCharts";
            this.tsmiCharts.Size = new System.Drawing.Size(184, 22);
            this.tsmiCharts.Text = "分析图表";
            // 
            // toolStripSeparator7
            // 
            this.toolStripSeparator7.Name = "toolStripSeparator7";
            this.toolStripSeparator7.Size = new System.Drawing.Size(181, 6);
            // 
            // tsmiRecords
            // 
            this.tsmiRecords.Name = "tsmiRecords";
            this.tsmiRecords.Size = new System.Drawing.Size(184, 22);
            this.tsmiRecords.Text = "检测记录";
            // 
            // tsmiLogs
            // 
            this.tsmiLogs.Name = "tsmiLogs";
            this.tsmiLogs.Size = new System.Drawing.Size(184, 22);
            this.tsmiLogs.Text = "运行日志";
            // 
            // toolStripSeparator8
            // 
            this.toolStripSeparator8.Name = "toolStripSeparator8";
            this.toolStripSeparator8.Size = new System.Drawing.Size(181, 6);
            // 
            // tsmiAlgorithm
            // 
            this.tsmiAlgorithm.Name = "tsmiAlgorithm";
            this.tsmiAlgorithm.Size = new System.Drawing.Size(184, 22);
            this.tsmiAlgorithm.Text = "算法参数";
            // 
            // tsmiHelp
            // 
            this.tsmiHelp.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiAbout});
            this.tsmiHelp.Name = "tsmiHelp";
            this.tsmiHelp.Size = new System.Drawing.Size(44, 21);
            this.tsmiHelp.Text = "帮助";
            // 
            // tsmiAbout
            // 
            this.tsmiAbout.Name = "tsmiAbout";
            this.tsmiAbout.Size = new System.Drawing.Size(100, 22);
            this.tsmiAbout.Text = "关于";
            // 
            // toolStrip1
            // 
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsbNew,
            this.tsbOpen,
            this.tsbSave,
            this.toolStripSeparator3,
            this.tsbProjectList,
            this.tsbProjectProperty,
            this.toolStripSeparator4,
            this.tsbAnalysis,
            this.tsbCharts,
            this.toolStripSeparator5,
            this.tsbRecords,
            this.tsbLogs,
            this.toolStripSeparator9,
            this.tsbAlgorithm,
            this.toolStripSeparator10,
            this.tsbAbout});
            this.toolStrip1.Location = new System.Drawing.Point(0, 25);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(6, 4, 6, 4);
            this.toolStrip1.Size = new System.Drawing.Size(1380, 40);
            this.toolStrip1.TabIndex = 1;
            // 
            // tsbNew
            // 
            this.tsbNew.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbNew.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tsbNew.Name = "tsbNew";
            this.tsbNew.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbNew.Size = new System.Drawing.Size(75, 29);
            this.tsbNew.Text = "新建工程";
            // 
            // tsbOpen
            // 
            this.tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbOpen.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tsbOpen.Name = "tsbOpen";
            this.tsbOpen.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbOpen.Size = new System.Drawing.Size(75, 29);
            this.tsbOpen.Text = "打开工程";
            // 
            // tsbSave
            // 
            this.tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbSave.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.tsbSave.Name = "tsbSave";
            this.tsbSave.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbSave.Size = new System.Drawing.Size(75, 29);
            this.tsbSave.Text = "保存工程";
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(6, 32);
            // 
            // tsbProjectList
            // 
            this.tsbProjectList.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbProjectList.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbProjectList.Name = "tsbProjectList";
            this.tsbProjectList.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbProjectList.Size = new System.Drawing.Size(75, 29);
            this.tsbProjectList.Text = "工程列表";
            // 
            // tsbProjectProperty
            // 
            this.tsbProjectProperty.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbProjectProperty.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbProjectProperty.Name = "tsbProjectProperty";
            this.tsbProjectProperty.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbProjectProperty.Size = new System.Drawing.Size(75, 29);
            this.tsbProjectProperty.Text = "工程属性";
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(6, 32);
            // 
            // tsbAnalysis
            // 
            this.tsbAnalysis.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAnalysis.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbAnalysis.Name = "tsbAnalysis";
            this.tsbAnalysis.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbAnalysis.Size = new System.Drawing.Size(99, 29);
            this.tsbAnalysis.Text = "图像处理与测量";
            // 
            // tsbCharts
            // 
            this.tsbCharts.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbCharts.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbCharts.Name = "tsbCharts";
            this.tsbCharts.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbCharts.Size = new System.Drawing.Size(75, 29);
            this.tsbCharts.Text = "分析图表";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(6, 32);
            // 
            // tsbRecords
            // 
            this.tsbRecords.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbRecords.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbRecords.Name = "tsbRecords";
            this.tsbRecords.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbRecords.Size = new System.Drawing.Size(75, 29);
            this.tsbRecords.Text = "检测记录";
            // 
            // tsbLogs
            // 
            this.tsbLogs.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbLogs.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbLogs.Name = "tsbLogs";
            this.tsbLogs.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbLogs.Size = new System.Drawing.Size(75, 29);
            this.tsbLogs.Text = "运行日志";
            // 
            // toolStripSeparator9
            // 
            this.toolStripSeparator9.Name = "toolStripSeparator9";
            this.toolStripSeparator9.Size = new System.Drawing.Size(6, 32);
            // 
            // tsbAlgorithm
            // 
            this.tsbAlgorithm.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAlgorithm.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbAlgorithm.Name = "tsbAlgorithm";
            this.tsbAlgorithm.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbAlgorithm.Size = new System.Drawing.Size(75, 29);
            this.tsbAlgorithm.Text = "算法参数";
            // 
            // toolStripSeparator10
            // 
            this.toolStripSeparator10.Name = "toolStripSeparator10";
            this.toolStripSeparator10.Size = new System.Drawing.Size(6, 32);
            // 
            // tsbAbout
            // 
            this.tsbAbout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.tsbAbout.Font = new System.Drawing.Font("Microsoft YaHei UI", 9.5F);
            this.tsbAbout.Name = "tsbAbout";
            this.tsbAbout.Padding = new System.Windows.Forms.Padding(6, 3, 6, 3);
            this.tsbAbout.Size = new System.Drawing.Size(51, 29);
            this.tsbAbout.Text = "关于";
            // 
            // panelContent
            // 
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(0, 65);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1380, 655);
            this.panelContent.TabIndex = 2;
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsslStatus,
            this.tsslProject,
            this.tsslClock});
            this.statusStrip1.Location = new System.Drawing.Point(0, 720);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1380, 26);
            this.statusStrip1.TabIndex = 3;
            // 
            // tsslStatus
            // 
            this.tsslStatus.Name = "tsslStatus";
            this.tsslStatus.Size = new System.Drawing.Size(1000, 21);
            this.tsslStatus.Spring = true;
            this.tsslStatus.Text = "就绪";
            this.tsslStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tsslProject
            // 
            this.tsslProject.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tsslProject.Name = "tsslProject";
            this.tsslProject.Size = new System.Drawing.Size(150, 21);
            this.tsslProject.Text = "未打开工程";
            // 
            // tsslClock
            // 
            this.tsslClock.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.tsslClock.Name = "tsslClock";
            this.tsslClock.Size = new System.Drawing.Size(120, 21);
            this.tsslClock.Text = "--:--:--";
            // 
            // timerClock
            // 
            this.timerClock.Enabled = true;
            this.timerClock.Interval = 1000;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1380, 746);
            this.Controls.Add(this.panelContent);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Microsoft YaHei UI", 9F);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(1180, 720);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "工业机器视觉分析图表软件 Demo";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem tsmiFile;
        private System.Windows.Forms.ToolStripMenuItem tsmiNew;
        private System.Windows.Forms.ToolStripMenuItem tsmiOpen;
        private System.Windows.Forms.ToolStripMenuItem tsmiImport;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem tsmiSave;
        private System.Windows.Forms.ToolStripMenuItem tsmiSaveAs;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem tsmiExit;
        private System.Windows.Forms.ToolStripMenuItem tsmiPages;
        private System.Windows.Forms.ToolStripMenuItem tsmiProjectList;
        private System.Windows.Forms.ToolStripMenuItem tsmiProjectProperty;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripMenuItem tsmiAnalysis;
        private System.Windows.Forms.ToolStripMenuItem tsmiCharts;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripMenuItem tsmiRecords;
        private System.Windows.Forms.ToolStripMenuItem tsmiLogs;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripMenuItem tsmiAlgorithm;
        private System.Windows.Forms.ToolStripMenuItem tsmiHelp;
        private System.Windows.Forms.ToolStripMenuItem tsmiAbout;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsbNew;
        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripButton tsbProjectList;
        private System.Windows.Forms.ToolStripButton tsbProjectProperty;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripButton tsbAnalysis;
        private System.Windows.Forms.ToolStripButton tsbCharts;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripButton tsbRecords;
        private System.Windows.Forms.ToolStripButton tsbLogs;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripButton tsbAlgorithm;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private System.Windows.Forms.ToolStripButton tsbAbout;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel tsslStatus;
        private System.Windows.Forms.ToolStripStatusLabel tsslProject;
        private System.Windows.Forms.ToolStripStatusLabel tsslClock;
        private System.Windows.Forms.Timer timerClock;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
