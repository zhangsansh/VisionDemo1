using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using VisionDemo1.Common;
using VisionDemo1.Models;
using VisionDemo1.Views;
using VisionDemo1.Views.Controls;
using VisionDemo1.Views.Pages;
using VisionDemo1.Views.Services;

namespace VisionDemo1
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序主入口。
        /// 正常启动：装配服务 → 运行主窗体（视觉工作台 + 顶部功能页面弹窗）。
        /// 自检启动：VisionDemo1.exe --selftest（无界面验证 分析 / 流程 / 持久化 链路）。
        /// 界面测试：VisionDemo1.exe --uitest（主窗体 + 工作台执行流程 + 各功能页面弹窗截图）。
        /// </summary>
        [STAThread]
        private static void Main(string[] args)
        {
            AppServices.Initialize();

            if (args != null && args.Length > 0 && string.Equals(args[0], "--selftest", StringComparison.OrdinalIgnoreCase))
            {
                Environment.ExitCode = SelfTest.Run();
                return;
            }

            if (args != null && args.Length > 0 && string.Equals(args[0], "--uitest", StringComparison.OrdinalIgnoreCase))
            {
                Environment.ExitCode = RunUiTest();
                return;
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            AppServices.DialogService = new DialogService();

            Application.ThreadException += (s, e) =>
            {
                AppServices.Log.Error("未处理的界面异常", e.Exception);
                MessageBox.Show("程序发生异常：" + e.Exception.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                AppServices.Log.Error("未处理的异常", e.ExceptionObject as Exception);
            };

            try
            {
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                AppServices.Log.Error("主窗体启动失败", ex);
                MessageBox.Show("程序启动失败：" + ex.Message, "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 界面冒烟测试：打开演示工程 → 三栏工作台执行一次真实流程（校验节点运行状态）→
        /// 依次以弹窗形式打开各功能页面并离屏截图，结果写入 Data\uitest_report.txt。
        /// </summary>
        private static int RunUiTest()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            AppServices.DialogService = new DialogService();

            List<string> lines = new List<string>();
            int exitCode = 0;

            try
            {
                using (MainForm form = new MainForm())
                {
                    form.Show();
                    Application.DoEvents();

                    // 启动即用：打开软件应自动有一份空白工程（未保存、无节点、无演示流程）
                    try
                    {
                        VisionProject startup = AppServices.Session.CurrentProject;
                        bool blankOk = startup != null
                            && startup.Flow != null
                            && startup.Flow.Nodes.Count == 0
                            && string.IsNullOrEmpty(AppServices.Session.CurrentProjectPath);
                        if (!blankOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 启动自动创建空白工程：{1}",
                            blankOk ? "PASS" : "FAIL", startup == null ? "无工程" : startup.Name));
                        SaveShot(form, "uitest_workbench_blank.png", lines);
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 启动空白工程检查异常：" + ex.Message);
                    }

                    IList<ProjectListItem> projects = AppServices.ProjectService.GetProjectList();

                    // 优先选带可用图像的演示工程，避免刚跑完自检时选到无图像的自检工程
                    ProjectListItem picked = null;
                    foreach (ProjectListItem item in projects)
                    {
                        if (item.Name != null && item.Name.Contains("演示"))
                        {
                            picked = item;
                            break;
                        }
                    }

                    if (picked == null && projects.Count > 0)
                    {
                        picked = projects[0];
                    }

                    VisionProject project = null;
                    if (picked != null)
                    {
                        project = AppServices.ProjectService.Load(picked.FilePath);
                        AppServices.Session.SetProject(project, picked.FilePath);
                        Application.DoEvents();
                        lines.Add("[PASS] 工作台载入工程：" + project.Name);
                    }

                    if (project != null && !string.IsNullOrWhiteSpace(project.ImagePath) && File.Exists(project.ImagePath))
                    {
                        AnalysisResult result = AppServices.VisionService.Analyze(project.ImagePath, project.Parameter, project.GetActiveRoi());
                        AppServices.Session.SetResult(result);
                        AppServices.RecordService.Append(AnalysisRecord.FromResult(project.Id, project.Name, result));
                        lines.Add(string.Format("[PASS] 分析链路：评分 {0:F1} {1}，轮廓 {2}，宽 {3:F2}mm",
                            result.Metrics.Score, result.Metrics.IsOk ? "OK" : "NG",
                            result.Metrics.ContourCount, result.Metrics.RectWidthMm));

                        // 工作台页面级验证：画布节点 → 执行 → 运行状态着色
                        try
                        {
                            string status = form.Workbench.ExecuteFlowForTest();
                            Application.DoEvents();

                            VisionFlow flow = form.Workbench.ViewModel.Flow;
                            int total = flow == null ? 0 : flow.Nodes.Count;
                            int success = 0;
                            int failed = 0;
                            if (flow != null)
                            {
                                foreach (FlowNode node in flow.Nodes)
                                {
                                    if (node.RunState == NodeRunState.Success)
                                    {
                                        success++;
                                    }
                                    else if (node.RunState == NodeRunState.Failed)
                                    {
                                        failed++;
                                    }
                                }
                            }

                            bool allOk = total > 0 && success == total;
                            if (!allOk)
                            {
                                exitCode = 2;
                            }

                            lines.Add(string.Format("[{0}] 工作台执行流程：{1}（成功 {2} / 失败 {3} / 共 {4}）",
                                allOk ? "PASS" : "FAIL", status, success, failed, total));
                        }
                        catch (Exception ex)
                        {
                            exitCode = 2;
                            lines.Add("[FAIL] 工作台执行流程异常：" + ex.Message);
                        }
                    }
                    else
                    {
                        lines.Add("[WARN] 演示工程未配置可用图像");
                    }

                    SaveShot(form, "uitest_workbench.png", lines);

                    // 每个工具的分析图相互独立：依次点开各检测工具，右侧应各自显示本工具缓存的那张图
                    try
                    {
                        FlowNodeType[] detectTypes =
                        {
                            FlowNodeType.Count, FlowNodeType.Defect, FlowNodeType.Dimension,
                            FlowNodeType.Locate, FlowNodeType.Recognize
                        };
                        List<string> hashes = new List<string>();
                        List<string> titles = new List<string>();
                        foreach (FlowNodeType type in detectTypes)
                        {
                            if (!form.Workbench.SelectNodeForTest(type))
                            {
                                continue;
                            }

                            Application.DoEvents();
                            hashes.Add(ImageHash(form.Workbench.ViewModel.PreviewImage));
                            titles.Add(form.Workbench.ImageTitleForTest);
                        }

                        bool distinct = hashes.Count == detectTypes.Length &&
                                        new HashSet<string>(hashes).Count == detectTypes.Length;
                        bool titled = titles.Count > 0 && titles.TrueForAll(t => t.Contains("工具"));
                        if (!distinct || !titled)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 每工具分析图独立：{1} / {2} 张互不相同 ｜ 标题“{3}”",
                            distinct && titled ? "PASS" : "FAIL", new HashSet<string>(hashes).Count, detectTypes.Length,
                            titles.Count > 0 ? titles[0] : "-"));
                        SaveShot(form, "uitest_workbench_toolimage.png", lines);
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 分析图独立性检查异常：" + ex.Message);
                    }

                    // 选中一个节点：属性面板应显示参数 / 状态 / 结果，右侧显示该节点结果图
                    try
                    {
                        if (form.Workbench.SelectNodeForTest(FlowNodeType.Defect))
                        {
                            Application.DoEvents();
                            SaveShot(form, "uitest_workbench_node.png", lines);
                            lines.Add("[PASS] 选中节点显示属性：" + form.Workbench.ViewModel.SelectedTitle);
                        }
                        else
                        {
                            lines.Add("[WARN] 未能选中缺陷检测节点");
                        }
                    }
                    catch (Exception ex)
                    {
                        lines.Add("[WARN] 选中节点驱动失败：" + ex.Message);
                    }

                    // 选中“图像源”节点：属性面板应出现“选择图像…”入口
                    try
                    {
                        if (form.Workbench.SelectNodeForTest(FlowNodeType.ImageSource))
                        {
                            Application.DoEvents();
                            SaveShot(form, "uitest_workbench_source.png", lines);
                            string sourceText = form.Workbench.ViewModel.SelectedSourceImageText;
                            bool hasText = !string.IsNullOrWhiteSpace(sourceText);
                            if (!hasText)
                            {
                                exitCode = 2;
                            }

                            lines.Add(string.Format("[{0}] 图像源可选图像入口：{1}",
                                hasText ? "PASS" : "FAIL", sourceText));

                            // 端到端：给图像源换一张图 → 执行 → 结果文字应带该文件名；再撤回工程图像后应恢复成功
                            FlowNode sourceNode = form.Workbench.ViewModel.SelectedNode;
                            string altPath = Path.Combine(AppPaths.DataDirectory, "uitest_source_alt.png");
                            SelfTest.CreateTestImage(altPath);
                            form.Workbench.ViewModel.SetSourceImage(sourceNode, altPath);
                            string altRunStatus = form.Workbench.ExecuteFlowForTest();
                            Application.DoEvents();
                            SaveShot(form, "uitest_workbench_source_alt.png", lines);

                            bool altOk = altRunStatus.Contains("成功") &&
                                         (sourceNode.RunMessage ?? string.Empty).Contains(Path.GetFileName(altPath));
                            if (!altOk)
                            {
                                exitCode = 2;
                            }

                            lines.Add(string.Format("[{0}] 图像源换图后执行：{1} ｜ 节点结果：{2}",
                                altOk ? "PASS" : "FAIL", altRunStatus, sourceNode.RunMessage));

                            form.Workbench.ViewModel.SetSourceImage(sourceNode, null);
                            form.Workbench.ExecuteFlowForTest();
                            Application.DoEvents();
                        }
                        else
                        {
                            lines.Add("[WARN] 未能选中图像源节点");
                        }
                    }
                    catch (Exception ex)
                    {
                        lines.Add("[WARN] 图像源节点检查失败：" + ex.Message);
                    }

                    // 工具箱拖放：数据格式必须能被画布接收，并能实际落节点
                    try
                    {
                        DataObject probe = new DataObject();
                        probe.SetData(typeof(FlowNodeType), FlowNodeType.Dimension);
                        probe.SetData(FlowCanvas.NodeTypeFormat, FlowNodeType.Dimension);
                        bool acceptNew = form.Workbench.Canvas.CanAcceptData(probe);

                        // 旧式打包（只按对象类型）也必须能接收，保证兼容
                        bool acceptLegacy = form.Workbench.Canvas.CanAcceptData(new DataObject(FlowNodeType.Locate));
                        if (!acceptNew || !acceptLegacy)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 工具箱拖放数据可被画布接收：新打包 {1} / 旧打包 {2}",
                            acceptNew && acceptLegacy ? "PASS" : "FAIL", acceptNew, acceptLegacy));

                        FlowNode added = form.Workbench.Canvas.AddNodeAtClientPoint(FlowNodeType.Dimension, new Point(120, 300));
                        bool addedOk = added != null && form.Workbench.ViewModel.Flow.Nodes.Contains(added);
                        if (!addedOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 拖放到画布生成节点：{1}",
                            addedOk ? "PASS" : "FAIL", added == null ? "未生成" : added.Title));

                        if (added != null)
                        {
                            form.Workbench.ViewModel.Flow.RemoveNode(added.Id);
                            form.Workbench.Canvas.Invalidate();
                            Application.DoEvents();
                        }
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 拖放检查异常：" + ex.Message);
                    }

                    // 三种运行方式：整个工程 / 到选中节点的流程 / 只运行选中工具
                    try
                    {
                        if (form.Workbench.SelectNodeForTest(FlowNodeType.Locate))
                        {
                            Application.DoEvents();
                            form.Workbench.ViewModel.RunSelectedChain();
                            Application.DoEvents();
                            SaveShot(form, "uitest_workbench_run_menu.png", lines);

                            FlowNode recognize = form.Workbench.ViewModel.Flow.Nodes.Find(n => n.Type == FlowNodeType.Recognize);
                            FlowNode locate = form.Workbench.ViewModel.Flow.Nodes.Find(n => n.Type == FlowNodeType.Locate);
                            bool chainOk = locate != null && locate.RunState == NodeRunState.Success &&
                                           recognize != null && recognize.RunState == NodeRunState.None &&
                                           form.Workbench.ViewModel.StatusText.Contains("到选中节点的流程");
                            if (!chainOk)
                            {
                                exitCode = 2;
                            }

                            lines.Add(string.Format("[{0}] 运行单个流程（到“{1}”）：{2}",
                                chainOk ? "PASS" : "FAIL", locate == null ? "?" : locate.Title,
                                form.Workbench.ViewModel.StatusText));

                            if (form.Workbench.SelectNodeForTest(FlowNodeType.Defect))
                            {
                                Application.DoEvents();
                                form.Workbench.ViewModel.RunSelectedTool();
                                Application.DoEvents();

                                FlowNode defect = form.Workbench.ViewModel.Flow.Nodes.Find(n => n.Type == FlowNodeType.Defect);
                                bool toolOk = defect != null && defect.RunState == NodeRunState.Success &&
                                              form.Workbench.ViewModel.StatusText.Contains("选中工具");
                                if (!toolOk)
                                {
                                    exitCode = 2;
                                }

                                lines.Add(string.Format("[{0}] 运行选中工具（{1}）：{2} ｜ 结果：{3}",
                                    toolOk ? "PASS" : "FAIL", defect == null ? "?" : defect.Title,
                                    form.Workbench.ViewModel.StatusText, defect == null ? "" : defect.RunMessage));
                            }
                        }

                        form.Workbench.ViewModel.RunWholeProject();
                        Application.DoEvents();
                        bool wholeOk = form.Workbench.ViewModel.StatusText.Contains("整个工程") &&
                                       form.Workbench.ViewModel.StatusText.Contains("成功");
                        if (!wholeOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 运行整个工程：{1}",
                            wholeOk ? "PASS" : "FAIL", form.Workbench.ViewModel.StatusText));
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 运行方式检查异常：" + ex.Message);
                    }

                    // 纵向（从上到下）画布：节点列对齐、连线端点方向、连线工具与右键连接、纵向排列
                    try
                    {
                        FlowCanvas canvas = form.Workbench.Canvas;
                        VisionFlow flow = form.Workbench.ViewModel.Flow;

                        // 1) 默认流程必须是纵向排列（x 相同、y 递增）
                        bool vertical = IsVerticalChain(flow);
                        if (!vertical)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 流程默认纵向排列（从上到下）：{1}",
                            vertical ? "PASS" : "FAIL", DescribeChain(flow)));

                        // 2) 连线工具开关
                        canvas.SetConnectMode(true);
                        bool modeOn = canvas.ConnectMode;
                        canvas.SetConnectMode(false);
                        bool modeOff = !canvas.ConnectMode;
                        if (!modeOn || !modeOff)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 连线工具开关：开 {1} / 关 {2}",
                            modeOn && modeOff ? "PASS" : "FAIL", modeOn, modeOff));

                        // 3) 断开再连：验证纵向连线可被断开并用“连接到”方式重建
                        FlowNode locate = flow.Nodes.Find(n => n.Type == FlowNodeType.Locate);
                        FlowNode recognize = flow.Nodes.Find(n => n.Type == FlowNodeType.Recognize);
                        if (locate != null && recognize != null)
                        {
                            int before = flow.Links.Count;
                            bool cut = canvas.DisconnectInput(recognize.Id);
                            bool reconnected = canvas.ConnectNodes(locate.Id, recognize.Id);
                            bool linkOk = cut && reconnected && flow.Links.Count == before;
                            if (!linkOk)
                            {
                                exitCode = 2;
                            }

                            lines.Add(string.Format("[{0}] 断开/重连（{1} → {2}）：连线 {3} 条",
                                linkOk ? "PASS" : "FAIL", locate.Title, recognize.Title, flow.Links.Count));
                        }

                        // 4) 纵向排列后仍然纵向
                        canvas.ArrangeVertical();
                        Application.DoEvents();
                        bool arranged = IsVerticalChain(flow);
                        if (!arranged)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 纵向排列按钮：{1}",
                            arranged ? "PASS" : "FAIL", DescribeChain(flow)));
                        SaveShot(form, "uitest_workbench_vertical.png", lines);
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 纵向画布检查异常：" + ex.Message);
                    }

                    // 鼠标中键框选 ROI + 右键整理 / 对齐
                    try
                    {
                        FlowCanvas canvas = form.Workbench.Canvas;
                        VisionFlow flow = form.Workbench.ViewModel.Flow;
                        canvas.ClearSelection();

                        // 框住单个工具 = 只选 1 个（“中键点/框一个”与“框一片”都支持）
                        FlowNode firstNode = flow.Nodes[0];
                        int onePicked = canvas.SelectNodesInWorldRect(
                            new RectangleF(firstNode.X + 4, firstNode.Y + 4, 24, 24));
                        bool oneOk = onePicked == 1 && canvas.SelectedCount == 1;
                        if (!oneOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 框选单个工具：选中 {1} 个", oneOk ? "PASS" : "FAIL", onePicked));
                        canvas.ClearSelection();

                        // 框住前 4 个节点（世界坐标 40,10 起、400×300）
                        int roiPicked = canvas.SelectNodesInWorldRect(new RectangleF(30, 10, 420, 300));
                        bool roiOk = roiPicked >= 3 && canvas.HasSelectionRoi && canvas.SelectedCount == roiPicked;
                        if (!roiOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 中键框选 ROI：选中 {1} 个工具 ｜ 区域高亮 {2}",
                            roiOk ? "PASS" : "FAIL", roiPicked, canvas.HasSelectionRoi));
                        SaveShot(form, "uitest_workbench_roi.png", lines);

                        // 整理成一列：选中节点 X 对齐、Y 递增
                        canvas.ArrangeSelectedVertical();
                        Application.DoEvents();
                        List<FlowNode> selected = new List<FlowNode>();
                        foreach (string id in canvas.SelectedNodeIds)
                        {
                            selected.Add(flow.Find(id));
                        }

                        bool tidyOk = selected.Count >= 3 && IsSameColumn(selected) && IsYAscending(selected);
                        if (!tidyOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 框选后整理成一列：{1} 个工具同列递增",
                            tidyOk ? "PASS" : "FAIL", selected.Count));

                        // 水平居中对齐 + 网格对齐
                        canvas.AlignSelectedCenterX();
                        canvas.SnapSelectedToGrid(20);
                        Application.DoEvents();
                        bool alignOk = IsSameColumn(selected) && IsOnGrid(selected, 20);
                        if (!alignOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 框选后居中对齐 / 20px 网格对齐",
                            alignOk ? "PASS" : "FAIL"));

                        // 复原：清空选择 + 整链纵向排列
                        canvas.ClearSelection();
                        canvas.ArrangeVertical();
                        Application.DoEvents();
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 框选 / 整理检查异常：" + ex.Message);
                    }

                    // 右侧图像区：分析结果 / 原图 双页签
                    try
                    {
                        int tabCount = form.Workbench.ImageTabCount;
                        form.Workbench.SelectImageTabForTest(1);
                        bool sourceVisible = form.Workbench.SourceTabHasImage;
                        SaveShot(form, "uitest_workbench_source_tab.png", lines);
                        form.Workbench.SelectImageTabForTest(0);

                        bool tabsOk = tabCount == 2 && sourceVisible;
                        if (!tabsOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 右侧图像双页签：页签 {1} 个 ｜ 原图有图 {2}",
                            tabsOk ? "PASS" : "FAIL", tabCount, sourceVisible));
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 图像双页签检查异常：" + ex.Message);
                    }

                    // 两个图像窗口的右键菜单（适应窗口 / 像素 / 拖动 / 移动 / 编辑）应完全一致
                    try
                    {
                        string[] resultMenu = form.Workbench.ResultViewerMenuTexts;
                        string[] sourceMenu = form.Workbench.SourceViewerMenuTexts;
                        bool menuOk = resultMenu.Length == sourceMenu.Length
                            && resultMenu.Length >= 10
                            && HasMenuItem(resultMenu, "适应窗口")
                            && HasMenuItem(resultMenu, "实际像素")
                            && HasMenuItem(resultMenu, "放大")
                            && HasMenuItem(resultMenu, "缩小")
                            && HasMenuItem(resultMenu, "重置视图")
                            && HasMenuItem(resultMenu, "拖动模式")
                            && HasMenuItem(resultMenu, "移动图像")
                            && HasMenuItem(resultMenu, "显示像素信息")
                            && HasMenuItem(resultMenu, "保存图片")
                            && HasMenuItem(resultMenu, "编辑图片");
                        if (!menuOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 两个图像窗口右键菜单：结果图 {1} 项 ｜ 原图 {2} 项",
                            menuOk ? "PASS" : "FAIL", resultMenu.Length, sourceMenu.Length));

                        // 真正弹一次菜单（非模态），确认“弹出 → 可见 → 收起”整条链路可用
                        form.Workbench.ShowImageMenuForTest();
                        Application.DoEvents();
                        bool menuVisible = form.Workbench.CurrentImageMenuVisible;
                        form.Workbench.CloseImageMenuForTest();
                        Application.DoEvents();
                        bool menuClosed = !form.Workbench.CurrentImageMenuVisible;
                        bool popupOk = menuVisible && menuClosed;
                        if (!popupOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 右键菜单弹出/收起：可见 {1} ｜ 已收起 {2}",
                            popupOk ? "PASS" : "FAIL", menuVisible, menuClosed));
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 图像右键菜单检查异常：" + ex.Message);
                    }

                    // Job 状态栏（QuickBuild 的 Job 面板）+ 工具树分组
                    try
                    {
                        VisionWorkbenchUC wb = form.Workbench;
                        wb.RunJobForTest();
                        Application.DoEvents();
                        bool jobOk = wb.JobBarVerdictText == "PASS" && wb.JobBarOutputCount > 0;
                        if (!jobOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] Job 状态栏：判定 {1} ｜ 输出值 {2} 行",
                            jobOk ? "PASS" : "FAIL", wb.JobBarVerdictText, wb.JobBarOutputCount));
                        SaveShot(form, "uitest_workbench_job.png", lines);

                        string[] modeOptions = wb.JobRunModeOptions;
                        bool modeOk = modeOptions.Length == 2 && modeOptions[0] == "单次运行" && modeOptions[1] == "连续运行";
                        bool groupOk = wb.PaletteGroupCount == 4 && wb.PaletteToolCount == 13;
                        if (!modeOk || !groupOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 工具箱分组：{1} 组 / {2} 个工具 ｜ 运行模式：{3}",
                            groupOk && modeOk ? "PASS" : "FAIL", wb.PaletteGroupCount, wb.PaletteToolCount,
                            string.Join("/", modeOptions)));
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] Job 状态栏检查异常：" + ex.Message);
                    }

                    // 应用向导（Application Wizard）：能打开、能按步骤前进、能生成流程
                    try
                    {
                        PageDialogForm wizardDialog = form.ShowPageDialog(PageKeys.Wizard);
                        Application.DoEvents();
                        ApplicationWizardUC wizardPage = wizardDialog == null ? null : wizardDialog.Page as ApplicationWizardUC;
                        bool wizardOk = wizardPage != null && wizardPage.ViewModel.StepCount == 6;
                        if (wizardOk)
                        {
                            VisionProject current = AppServices.Session.CurrentProject;
                            string image = current == null ? string.Empty : current.ImagePath;
                            if (!string.IsNullOrWhiteSpace(image) && System.IO.File.Exists(image))
                            {
                                wizardPage.ViewModel.ImagePath = image;
                                wizardPage.AdvanceToStepForTest(2);
                                Application.DoEvents();
                                wizardOk = wizardPage.ViewModel.CurrentStep == 2 &&
                                    wizardPage.ViewModel.Parameters.Count > 0;
                            }

                            SaveShot(wizardDialog, "uitest_wizard.png", lines);
                        }

                        if (!wizardOk)
                        {
                            exitCode = 2;
                        }

                        lines.Add(string.Format("[{0}] 应用向导：步骤 {1} ｜ 当前 {2} ｜ 参数 {3} 行",
                            wizardOk ? "PASS" : "FAIL",
                            wizardPage == null ? 0 : wizardPage.ViewModel.StepCount,
                            wizardPage == null ? -1 : wizardPage.ViewModel.CurrentStep,
                            wizardPage == null ? 0 : wizardPage.ViewModel.Parameters.Count));

                        if (wizardDialog != null && !wizardDialog.IsDisposed)
                        {
                            wizardDialog.Close();
                            wizardDialog.Dispose();
                            Application.DoEvents();
                        }
                    }
                    catch (Exception ex)
                    {
                        exitCode = 2;
                        lines.Add("[FAIL] 应用向导检查异常：" + ex.Message);
                    }

                    // 顶部按钮 → 弹窗页面
                    string[] pageKeys =
                    {
                        PageKeys.ImageAnalysis, PageKeys.Charts, PageKeys.Records, PageKeys.Logs,
                        PageKeys.ProjectList, PageKeys.ProjectProperty, PageKeys.AlgorithmSetting,
                        PageKeys.Wizard
                    };
                    string[] files =
                    {
                        "uitest_analysis.png", "uitest_charts.png", "uitest_records.png", "uitest_logs.png",
                        "uitest_projects.png", "uitest_property.png", "uitest_setting.png", "uitest_wizard_page.png"
                    };

                    for (int i = 0; i < pageKeys.Length; i++)
                    {
                        PageDialogForm dialog = null;
                        try
                        {
                            dialog = form.ShowPageDialog(pageKeys[i]);
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(120);
                            Application.DoEvents();

                            if (dialog == null)
                            {
                                exitCode = 2;
                                lines.Add("[FAIL] 弹窗页面创建失败：" + pageKeys[i]);
                                continue;
                            }

                            SaveShot(dialog, files[i], lines);
                            lines.Add("[PASS] 弹窗页面：" + pageKeys[i]);
                        }
                        catch (Exception ex)
                        {
                            exitCode = 2;
                            lines.Add("[FAIL] 弹窗页面异常：" + pageKeys[i] + " -> " + ex.Message);
                        }
                        finally
                        {
                            if (dialog != null && !dialog.IsDisposed)
                            {
                                dialog.Close();
                                dialog.Dispose();
                                Application.DoEvents();
                            }
                        }
                    }

                    // 帮助文档：帮助菜单 / F1 打开的就是 docs\使用帮助文档.md，必须能定位到
                    string helpPath = MainForm.ResolveHelpDocumentPath();
                    bool helpOk = helpPath != null;
                    if (!helpOk)
                    {
                        exitCode = 2;
                    }

                    lines.Add(string.Format("[{0}] 帮助文档可定位：{1}",
                        helpOk ? "PASS" : "FAIL", helpOk ? helpPath : "未找到 docs\\使用帮助文档.md"));

                    form.Hide();

                    // 退出确认弹窗：应提供“保存 / 取消”两个按钮
                    try
                    {
                        using (ExitConfirmForm exit = new ExitConfirmForm())
                        {
                            exit.Show();
                            Application.DoEvents();
                            System.Threading.Thread.Sleep(120);
                            Application.DoEvents();
                            SaveShot(exit, "uitest_exit_confirm.png", lines);

                            List<string> buttonTexts = new List<string>();
                            foreach (Control root in exit.Controls)
                            {
                                CollectButtonTexts(root, buttonTexts);
                            }

                            bool both = buttonTexts.Contains("保存") && buttonTexts.Contains("取消");
                            if (!both)
                            {
                                exitCode = 2;
                            }

                            lines.Add(string.Format("[{0}] 退出确认弹窗按钮：{1}",
                                both ? "PASS" : "FAIL", string.Join(" / ", buttonTexts.ToArray())));
                            exit.Hide();
                        }
                    }
                    catch (Exception ex)
                    {
                        lines.Add("[WARN] 退出确认弹窗检查失败：" + ex.Message);
                    }
                }
            }
            catch (Exception ex)
            {
                exitCode = 2;
                lines.Add("[FAIL] 界面测试异常：" + ex);
                AppServices.Log.Error("界面冒烟测试失败", ex);
            }

            lines.Add(exitCode == 0 ? "UITEST OK" : "UITEST FAIL");
            try
            {
                File.WriteAllText(Path.Combine(AppPaths.DataDirectory, "uitest_report.txt"),
                    string.Join(Environment.NewLine, lines.ToArray()), new UTF8Encoding(true));
            }
            catch (Exception)
            {
            }

            return exitCode;
        }

        /// <summary>递归收集按钮文案（用于校验弹窗按钮）。</summary>
        /// <summary>把位图转成内容摘要，用来判断两张分析图是否同一张（测试专用）。</summary>
        private static string ImageHash(Image image)
        {
            if (image == null)
            {
                return "null";
            }

            using (MemoryStream stream = new MemoryStream())
            {
                image.Save(stream, System.Drawing.Imaging.ImageFormat.Png);
                byte[] bytes = stream.ToArray();
                uint hash = 2166136261;
                foreach (byte b in bytes)
                {
                    hash = (hash ^ b) * 16777619;
                }

                return bytes.Length + ":" + hash.ToString("X8");
            }
        }

        private static void CollectButtonTexts(Control root, List<string> texts)
        {
            foreach (Control child in root.Controls)
            {
                Button button = child as Button;
                if (button != null)
                {
                    texts.Add(button.Text);
                }

                CollectButtonTexts(child, texts);
            }
        }

        /// <summary>判断菜单项文字列表里是否有包含 keyword 的项。</summary>
        private static bool HasMenuItem(string[] texts, string keyword)
        {
            if (texts == null)
            {
                return false;
            }

            foreach (string text in texts)
            {
                if (text != null && text.Contains(keyword))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>判断一组节点是否在同一列（X 相同）。</summary>
        private static bool IsSameColumn(List<FlowNode> nodes)
        {
            if (nodes.Count == 0)
            {
                return false;
            }

            foreach (FlowNode node in nodes)
            {
                if (node == null || node.X != nodes[0].X)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>判断一组节点是否按 Y 递增（从上到下）。</summary>
        private static bool IsYAscending(List<FlowNode> nodes)
        {
            for (int i = 1; i < nodes.Count; i++)
            {
                if (nodes[i] == null || nodes[i - 1] == null || nodes[i].Y <= nodes[i - 1].Y)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>判断一组节点是否都落在 grid 网格上。</summary>
        private static bool IsOnGrid(List<FlowNode> nodes, int grid)
        {
            foreach (FlowNode node in nodes)
            {
                if (node == null || node.X % grid != 0 || node.Y % grid != 0)
                {
                    return false;
                }
            }

            return true;
        }

        /// <summary>判断执行链是否“从上到下”：同一列且 y 严格递增。</summary>
        private static bool IsVerticalChain(VisionFlow flow)
        {
            if (flow == null)
            {
                return false;
            }

            List<FlowNode> chain = flow.GetChain();
            if (chain.Count < 2)
            {
                return false;
            }

            for (int i = 1; i < chain.Count; i++)
            {
                if (chain[i].X != chain[0].X || chain[i].Y <= chain[i - 1].Y)
                {
                    return false;
                }
            }

            return true;
        }

        private static string DescribeChain(VisionFlow flow)
        {
            if (flow == null)
            {
                return "无流程";
            }

            List<FlowNode> chain = flow.GetChain();
            List<string> parts = new List<string>();
            foreach (FlowNode node in chain)
            {
                parts.Add(string.Format("{0}({1},{2})", FlowCatalog.GetShortCode(node.Type), node.X, node.Y));
            }

            return string.Join(" → ", parts.ToArray());
        }

        /// <summary>离屏截图：控件（窗体 / 弹窗）→ Data 目录 PNG。</summary>
        private static void SaveShot(Control surface, string fileName, List<string> lines)
        {
            try
            {
                if (surface.Width <= 0 || surface.Height <= 0)
                {
                    lines.Add("[WARN] 截图跳过高为 0：" + fileName);
                    return;
                }

                Application.DoEvents();
                System.Threading.Thread.Sleep(150);
                Application.DoEvents();

                using (Bitmap bitmap = new Bitmap(surface.Width, surface.Height))
                {
                    surface.DrawToBitmap(bitmap, new Rectangle(0, 0, surface.Width, surface.Height));
                    string path = Path.Combine(AppPaths.DataDirectory, fileName);
                    bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
                    lines.Add("[PASS] 截图：" + fileName);
                }
            }
            catch (Exception ex)
            {
                lines.Add("[WARN] 截图失败 " + fileName + " -> " + ex.Message);
            }
        }
    }
}
