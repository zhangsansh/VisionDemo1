using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using VisionDemo1.Common;
using VisionDemo1.ViewModels;
using VisionDemo1.Views.Pages;

namespace VisionDemo1.Views
{
    /// <summary>
    /// 主窗体：顶部为“工程 / 功能页面”按钮条，中间常驻“视觉工作台”三栏页面
    /// （左：视觉工具箱 + 工具属性；中：流程画布；右：图像显示）。
    /// 点击顶部的功能页面按钮，会以弹窗形式打开对应二级页面（工程列表、工程属性、
    /// 图像处理与测量、分析图表、检测记录、运行日志、算法参数），关闭后回到工作台。
    /// </summary>
    public partial class MainForm : Form
    {

        private readonly MainViewModel _vm;
        private readonly List<PageNode> _registry = PageRegistry.Build();
        private readonly Dictionary<string, PageDialogForm> _dialogs =
            new Dictionary<string, PageDialogForm>(StringComparer.OrdinalIgnoreCase);

        private VisionWorkbenchUC _workbench;

        /// <summary>退出确认已完成，第二次 Close 时不再弹窗。</summary>
        private bool _closingConfirmed;

        public MainForm()
        {
            InitializeComponent();

            _vm = new MainViewModel();
            BuildWorkbench();
            BindCommands();
            BuildHelpMenu();
            BuildWizardEntry();
            BindViewModel();

            timerClock.Tick += (s, e) => tsslClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            tsslClock.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            AppServices.Navigation.NavigateRequested += OnNavigateRequested;
        }

        /// <summary>常驻的视觉工作台页面（自动化测试可直接取用）。</summary>
        public VisionWorkbenchUC Workbench
        {
            get { return _workbench; }
        }

        private void BuildWorkbench()
        {
            _workbench = new VisionWorkbenchUC { Dock = DockStyle.Fill };
            panelContent.Controls.Add(_workbench);
        }

        #region 帮助文档（帮助菜单 + F1）

        /// <summary>
        /// 帮助菜单：在 Designer 生成的“关于”之前插入“使用帮助文档（F1）”，
        /// 并注册 F1 快捷键（KeyPreview，窗体级生效，不影响画布/图像控件自己的按键）。
        /// </summary>
        private void BuildHelpMenu()
        {
            ToolStripMenuItem docItem = new ToolStripMenuItem("使用帮助文档（F1）");
            docItem.Click += (s, e) => OpenHelpDocument();
            tsmiHelp.DropDownItems.Insert(0, docItem);
            tsmiHelp.DropDownItems.Insert(1, new ToolStripSeparator());

            KeyPreview = true;
            KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.F1)
                {
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    OpenHelpDocument();
                }
            };
        }

        /// <summary>
        /// 定位帮助文档：优先 exe 同级 docs\使用帮助文档.md（csproj 已复制），
        /// 其次从 bin\Debug 往上找工程源码里的 docs 目录（VS 里 F5 调试时同样能打开）。
        /// 找不到返回 null。
        /// </summary>
        public static string ResolveHelpDocumentPath()
        {
            string[] candidates =
            {
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "docs", "使用帮助文档.md"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "docs", "使用帮助文档.md")
            };

            foreach (string candidate in candidates)
            {
                string full = Path.GetFullPath(candidate);
                if (File.Exists(full))
                {
                    return full;
                }
            }

            return null;
        }

        /// <summary>用系统默认程序打开帮助文档；找不到时给出明确提示而不是静默失败。</summary>
        private void OpenHelpDocument()
        {
            string path = ResolveHelpDocumentPath();
            if (path == null)
            {
                MessageBox.Show(this,
                    "未找到 docs\\使用帮助文档.md。\r\n请确认程序目录下的 docs 文件夹存在，或从源码目录打开同名文件。",
                    "使用帮助文档", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                tsslStatus.Text = "已打开帮助文档：" + path;
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "打开帮助文档失败：" + ex.Message + "\r\n路径：" + path,
                    "使用帮助文档", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        #endregion

        #region 应用向导入口（菜单 + 工具栏）

        /// <summary>
        /// 在“帮助”菜单与工具栏加上“应用向导…”入口（对照 VisionPro 的 Application Wizard）。
        /// 入口用代码插入，避免改动会随设计器重新生成的 Designer 文件。
        /// </summary>
        private void BuildWizardEntry()
        {
            ToolStripMenuItem wizardItem = new ToolStripMenuItem("应用向导…");
            wizardItem.Click += (s, e) => ShowPageDialog(PageKeys.Wizard);
            tsmiHelp.DropDownItems.Add(new ToolStripSeparator());
            tsmiHelp.DropDownItems.Add(wizardItem);

            ToolStrip toolStrip = tsbAbout == null ? null : tsbAbout.Owner;
            if (toolStrip != null)
            {
                ToolStripButton button = new ToolStripButton("应用向导")
                {
                    DisplayStyle = ToolStripItemDisplayStyle.Text,
                    ToolTipText = "分步生成一个可运行的视觉应用（Application Wizard）"
                };
                button.Click += (s, e) => ShowPageDialog(PageKeys.Wizard);

                int index = toolStrip.Items.IndexOf(tsbAbout);
                toolStrip.Items.Insert(index, new ToolStripSeparator());
                toolStrip.Items.Insert(index, button);
            }
        }

        #endregion

        private void BindCommands()
        {
            tsmiNew.Click += (s, e) => _vm.NewProjectCommand.Execute(null);
            tsbNew.Click += (s, e) => _vm.NewProjectCommand.Execute(null);

            tsmiOpen.Click += (s, e) => _vm.OpenProjectCommand.Execute(null);
            tsbOpen.Click += (s, e) => _vm.OpenProjectCommand.Execute(null);

            tsmiImport.Click += (s, e) => _vm.ImportProjectCommand.Execute(null);

            tsmiSave.Click += (s, e) => _vm.SaveProjectCommand.Execute(null);
            tsbSave.Click += (s, e) => _vm.SaveProjectCommand.Execute(null);
            tsmiSaveAs.Click += (s, e) => _vm.SaveAsProjectCommand.Execute(null);

            tsmiExit.Click += (s, e) => _vm.ExitCommand.Execute(null);
            tsmiAbout.Click += (s, e) => _vm.AboutCommand.Execute(null);
            tsbAbout.Click += (s, e) => _vm.AboutCommand.Execute(null);

            // 功能页面按钮：点击后弹出对应设计页面
            tsbProjectList.Click += (s, e) => ShowPageDialog(PageKeys.ProjectList);
            tsmiProjectList.Click += (s, e) => ShowPageDialog(PageKeys.ProjectList);
            tsbProjectProperty.Click += (s, e) => ShowPageDialog(PageKeys.ProjectProperty);
            tsmiProjectProperty.Click += (s, e) => ShowPageDialog(PageKeys.ProjectProperty);
            tsbAnalysis.Click += (s, e) => ShowPageDialog(PageKeys.ImageAnalysis);
            tsmiAnalysis.Click += (s, e) => ShowPageDialog(PageKeys.ImageAnalysis);
            tsbCharts.Click += (s, e) => ShowPageDialog(PageKeys.Charts);
            tsmiCharts.Click += (s, e) => ShowPageDialog(PageKeys.Charts);
            tsbRecords.Click += (s, e) => ShowPageDialog(PageKeys.Records);
            tsmiRecords.Click += (s, e) => ShowPageDialog(PageKeys.Records);
            tsbLogs.Click += (s, e) => ShowPageDialog(PageKeys.Logs);
            tsmiLogs.Click += (s, e) => ShowPageDialog(PageKeys.Logs);
            tsbAlgorithm.Click += (s, e) => ShowPageDialog(PageKeys.AlgorithmSetting);
            tsmiAlgorithm.Click += (s, e) => ShowPageDialog(PageKeys.AlgorithmSetting);
        }

        private void BindViewModel()
        {
            _vm.PropertyChanged += (s, e) =>
            {
                switch (e.PropertyName)
                {
                    case "WindowTitle":
                        Text = _vm.WindowTitle;
                        break;
                    case "StatusText":
                        tsslStatus.Text = _vm.StatusText;
                        break;
                    case "ProjectSummary":
                        tsslProject.Text = _vm.ProjectSummary;
                        break;
                    case "ProjectPathText":
                        tsslProject.ToolTipText = _vm.ProjectPathText;
                        break;
                }
            };

            _vm.ExitRequested += (s, e) => Close();

            Text = _vm.WindowTitle;
            tsslStatus.Text = _vm.StatusText;
            tsslProject.Text = _vm.ProjectSummary;
            tsslProject.ToolTipText = _vm.ProjectPathText;
        }

        private void OnNavigateRequested(string pageKey)
        {
            NavigateTo(pageKey);
        }

        /// <summary>
        /// 兼容原导航入口：工作台直接激活；其它页面以弹窗形式打开。
        /// </summary>
        public void NavigateTo(string pageKey)
        {
            if (string.Equals(pageKey, PageKeys.Workbench, StringComparison.OrdinalIgnoreCase))
            {
                if (_workbench != null)
                {
                    _workbench.BringToFront();
                    _workbench.Focus();
                }

                return;
            }

            ShowPageDialog(pageKey);
        }

        /// <summary>
        /// 弹出功能页面（已打开则前置）。返回承载页面的弹窗，页面创建失败时返回 null。
        /// </summary>
        public PageDialogForm ShowPageDialog(string pageKey)
        {
            PageDialogForm dialog;
            if (_dialogs.TryGetValue(pageKey, out dialog) && !dialog.IsDisposed)
            {
                if (dialog.WindowState == FormWindowState.Minimized)
                {
                    dialog.WindowState = FormWindowState.Normal;
                }

                dialog.BringToFront();
                dialog.Activate();
                return dialog;
            }

            PageNode node = PageRegistry.Find(pageKey, _registry);
            UserControl page = PageFactory.Create(pageKey);
            if (page == null)
            {
                return null;
            }

            dialog = new PageDialogForm(pageKey, node == null ? pageKey : node.Text,
                node == null ? string.Empty : node.Hint, page);
            dialog.FormClosed += (s, e) =>
            {
                _dialogs.Remove(pageKey);
            };

            _dialogs[pageKey] = dialog;
            dialog.Show(this);
            return dialog;
        }

        /// <summary>按页面 Key 取页面实例（工作台直接返回，其它页面打开弹窗后返回其页面）。</summary>
        public UserControl GetPage(string pageKey)
        {
            if (string.Equals(pageKey, PageKeys.Workbench, StringComparison.OrdinalIgnoreCase))
            {
                return _workbench;
            }

            PageDialogForm dialog = ShowPageDialog(pageKey);
            return dialog == null ? null : dialog.Page;
        }

        /// <summary>
        /// 关闭主窗体：有未保存修改时弹出“保存 / 取消”确认页。
        /// 保存 = 先保存工程再关闭；取消 = 不保存直接关闭；关闭确认窗或 Esc = 继续留在程序。
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (_closingConfirmed || e.CloseReason != CloseReason.UserClosing ||
                AppServices.Session == null || !AppServices.Session.IsDirty)
            {
                base.OnFormClosing(e);
                return;
            }

            ExitChoice choice;
            using (ExitConfirmForm confirm = new ExitConfirmForm())
            {
                confirm.ShowDialog(this);
                choice = confirm.Choice;
            }

            if (choice == ExitChoice.Stay)
            {
                e.Cancel = true;
                return;
            }

            if (choice == ExitChoice.SaveAndExit)
            {
                e.Cancel = true;
                _vm.SaveProjectCommand.Execute(null);

                if (AppServices.Session.IsDirty)
                {
                    // 保存被取消或失败：不退出，避免丢失修改
                    AppServices.DialogService.ShowWarning("工程未保存（保存被取消或保存失败），已取消退出。");
                    return;
                }

                _closingConfirmed = true;
                BeginInvoke(new Action(Close));
                return;
            }

            // 取消：不保存直接退出
            _closingConfirmed = true;
            base.OnFormClosing(e);
        }
    }
}
