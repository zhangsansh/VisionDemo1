using System;
using System.Collections.Generic;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using OpenCvSharp;
using VisionDemo1.BLL;
using VisionDemo1.Models;
using VisionDemo1.ViewModels;

namespace VisionDemo1.Common
{
    /// <summary>
    /// 无界面自检：验证 OpenCV 原生库加载、分析链路、工程保存/导入、记录持久化与导出。
    /// 运行方式：VisionDemo1.exe --selftest，结果输出到控制台与 Data\selftest_report.txt。
    /// </summary>
    public static class SelfTest
    {
        public static int Run()
        {
            List<string> lines = new List<string>();
            int failures = 0;

            Action<string, bool> check = (name, ok) =>
            {
                lines.Add(string.Format("[{0}] {1}", ok ? "PASS" : "FAIL", name));
                if (!ok)
                {
                    failures++;
                }
            };

            AnalysisResult result = null;
            try
            {
                AppPaths.EnsureAll();

                // 1) 生成一张模拟工业检测图（灰度背景 + 亮块 + 暗圆孔）
                string imagePath = Path.Combine(AppPaths.DataDirectory, "selftest_sample.png");
                CreateTestImage(imagePath);
                check("生成测试图像", File.Exists(imagePath) && new FileInfo(imagePath).Length > 0);

                // 2) 新建工程并保存到工程目录
                VisionProject project = AppServices.ProjectService.CreateNew("自检工程", "AUTO-TEST-01");
                string projectPath = Path.Combine(AppPaths.DataDirectory, "selftest", "selftest.vprj");
                AppServices.ProjectService.Save(project, projectPath);
                check("保存工程文件", File.Exists(projectPath));

                // 3) 执行分析（含 ROI）
                result = AppServices.VisionService.Analyze(imagePath, project.Parameter, project.GetActiveRoi());
                check("灰度均值有效", result.Metrics.Mean > 0);
                check("评分区间 0-100", result.Metrics.Score >= 0 && result.Metrics.Score <= 100);
                check("直方图 256 bin", result.Histogram != null && result.Histogram.Length == 256);
                check("投影曲线非空", result.ColumnProfile != null && result.ColumnProfile.Length > 0);
                check("轮廓被检出", result.Metrics.ContourCount > 0);

                check("ROI 生效", result.Metrics.RoiWidth == project.Rois[0].Width);
                check("结果图生成", result.ProcessedImage != null && result.ProcessedImage.Width > 0);
                check("耗时已记录", result.Metrics.ElapsedMs >= 0);

                string resultImage = Path.Combine(AppPaths.DataDirectory, "selftest_result.png");
                AppServices.VisionService.SaveBitmap(result.ProcessedImage, resultImage);
                check("保存结果图像", File.Exists(resultImage));

                // 3.1) 可视化流程：五类检测节点 + 图像源 + 结果判定 + 连线 + 执行
                VisionFlow flow = VisionFlow.CreateDefault();
                check("示例流程结构", flow.Nodes.Count == 7 && flow.Links.Count == 6 && flow.GetChain().Count == 7);

                string rejectReason;
                bool rejectDuplicate = !flow.Connect(flow.Nodes[0].Id, flow.Nodes[2].Id, out rejectReason);

                FlowRunResult flowRun = AppServices.FlowService.Run(imagePath, flow, project.Parameter, project.GetActiveRoi());
                check("流程执行成功", flowRun.Success && flowRun.Steps.Count == 7);
                check("流程输出图生成", flowRun.FinalImage != null && flowRun.FinalImage.Width > 0);
                check("连线规则校验", rejectDuplicate);
                check("计数节点有结果", HasStep(flowRun, "计数", "目标"));
                check("缺陷节点有结果", HasStep(flowRun, "缺陷", "缺陷"));
                check("尺寸节点有结果", HasStep(flowRun, "尺寸", "mm"));
                check("定位节点有结果", HasStep(flowRun, "定位", "px"));
                check("识别节点有结果", HasStep(flowRun, "识别", "目标"));

                // 3.1.1) 端子与 Job 判定（QuickBuild：工具输出端子 → 结果判定 → Job PASS/FAIL）
                check("Job 判定 PASS", flowRun.Verdict == JobVerdict.Pass && flowRun.VerdictMessage.Contains("PASS"));
                check("端子输出已汇总", flowRun.Values.ContainsKey("count.total") &&
                                          flowRun.Values.ContainsKey("dimension.width") &&
                                          flowRun.Values.ContainsKey("locate.angle") &&
                                          flowRun.Values["dimension.width"] > 0);
                check("结果判定节点有结论", HasStep(flowRun, "结果判定", "判定 PASS"));
                check("工具组归一", flow.Groups.Count >= 4 &&
                                      flow.Nodes.TrueForAll(n => !string.IsNullOrEmpty(n.GroupId)) &&
                                      flow.GetGroupName(flow.Nodes.Find(n => n.Type == FlowNodeType.Result)) == "结果判定");
                check("端子目录完整", FlowCatalog.GetTerminals(FlowNodeType.Result).Length == 3 &&
                                        FlowCatalog.GetTerminals(FlowNodeType.Dimension, TerminalDirection.Output).Length == 3);

                // 3.1.2) Job 报告 / 统计 / 导出
                JobReport jobReport = AppServices.JobService.Record(flowRun, project);
                check("Job 报告生成", jobReport.Values.Count >= 5 && jobReport.Verdict == JobVerdict.Pass &&
                                        jobReport.SuccessCount == jobReport.StepCount);
                check("Job 统计累计", AppServices.JobService.Statistics.TotalCount == 1 &&
                                        AppServices.JobService.Statistics.PassCount == 1);
                string jobReportPath = Path.Combine(AppPaths.DataDirectory, "selftest_job_report.txt");
                AppServices.JobService.ExportReport(jobReport, jobReportPath);
                check("Job 报告导出", File.Exists(jobReportPath) && new FileInfo(jobReportPath).Length > 0);

                // 3.1.3) 判定规则反向：阈值不可能满足时，结果判定节点与 Job 都应为 FAIL
                FlowNode resultNode = flow.Nodes.Find(n => n.Type == FlowNodeType.Result);
                resultNode.SetNumber(FlowParamKeys.RuleThreshold, 999999);
                using (FlowRunResult ruleRun = AppServices.FlowService.Run(imagePath, flow, project.Parameter, project.GetActiveRoi()))
                {
                    check("判定规则反向生效", ruleRun.Verdict == JobVerdict.Fail && !ruleRun.Success &&
                        HasStep(ruleRun, "结果判定", "判定 FAIL"));
                }

                resultNode.SetNumber(FlowParamKeys.RuleThreshold, 1);

                // 恢复默认阈值后再跑一次，把各节点的运行状态刷回“成功”
                using (FlowRunResult restoreRun = AppServices.FlowService.Run(imagePath, flow, project.Parameter, project.GetActiveRoi()))
                {
                    check("恢复规则后重新判定 PASS", restoreRun.Verdict == JobVerdict.Pass);
                }

                // 画布着色依据：每个节点都应回写“成功 + 结果文字”
                bool allNodeSuccess = true;
                foreach (FlowNode node in flow.Nodes)
                {
                    if (node.RunState != NodeRunState.Success || string.IsNullOrWhiteSpace(node.RunMessage))
                    {
                        allNodeSuccess = false;
                    }
                }

                check("节点运行状态全部成功", allNodeSuccess);

                string flowImage = Path.Combine(AppPaths.DataDirectory, "selftest_flow.png");
                AppServices.VisionService.SaveBitmap(flowRun.FinalImage, flowImage);
                check("流程结果图已保存", File.Exists(flowImage));
                flowRun.Dispose();

                // 3.2) 流程随工程保存 / 重新载入（模拟导入打开）
                project.Flow = flow;
                AppServices.ProjectService.Save(project, projectPath);
                VisionProject reloadedFlow = AppServices.ProjectService.Load(projectPath);
                check("流程持久化一致", reloadedFlow.Flow != null &&
                                          reloadedFlow.Flow.Nodes.Count == flow.Nodes.Count &&
                                          reloadedFlow.Flow.Links.Count == flow.Links.Count &&
                                          reloadedFlow.Flow.Nodes.Exists(n => n.Type == FlowNodeType.Recognize));

                // 3.3) 节点参数：改参数保存 → 重新载入一致（工作台属性面板的写入路径）
                FlowNode countNode = flow.Nodes.Find(n => n.Type == FlowNodeType.Count);
                FlowNode dimensionNode = flow.Nodes.Find(n => n.Type == FlowNodeType.Dimension);
                countNode.SetNumber(FlowParamKeys.Threshold, 99);
                countNode.SetBool(FlowParamKeys.Invert, true);

                // 3.4) 失败着色：把尺寸节点最小轮廓面积调到不可能满足，执行后该节点应判为 Failed
                dimensionNode.SetNumber(FlowParamKeys.MinArea, 200000);
                project.Flow = flow;
                AppServices.ProjectService.Save(project, projectPath);

                using (FlowRunResult failRun = AppServices.FlowService.Run(imagePath, flow, project.Parameter, project.GetActiveRoi()))
                {
                    check("尺寸节点失败判定", dimensionNode.RunState == NodeRunState.Failed && !failRun.Success);
                    check("前序节点仍成功", countNode.RunState == NodeRunState.Success);
                }

                VisionProject reloadedParam = AppServices.ProjectService.Load(projectPath);
                FlowNode reloadedCount = reloadedParam.Flow.Nodes.Find(n => n.Type == FlowNodeType.Count);
                FlowNode reloadedDimension = reloadedParam.Flow.Nodes.Find(n => n.Type == FlowNodeType.Dimension);
                check("节点参数持久化", reloadedCount != null && reloadedDimension != null &&
                                          reloadedCount.GetNumber(FlowParamKeys.Threshold) == 99 &&
                                          reloadedCount.GetBool(FlowParamKeys.Invert) &&
                                          reloadedDimension.GetNumber(FlowParamKeys.MinArea) == 200000);

                // 3.5) 图像源单独选图：优先使用 → 文件缺失回落工程图像 → 随工程保存
                FlowNode sourceNode = flow.Nodes.Find(n => n.Type == FlowNodeType.ImageSource);
                string nodeImagePath = Path.Combine(AppPaths.DataDirectory, "selftest_nodesource.png");
                using (Mat alt = new Mat(240, 320, MatType.CV_8UC1, new Scalar(180)))
                {
                    Cv2.Circle(alt, new Point(160, 120), 40, new Scalar(30), -1);
                    Cv2.ImWrite(nodeImagePath, alt);
                }

                sourceNode.ImagePath = nodeImagePath;
                check("图像源选图优先于工程图像", VisionFlowService.ResolveFlowImagePath(flow, imagePath) == nodeImagePath);

                // 恢复尺寸节点参数，保证本轮流程可整体成功
                dimensionNode.SetNumber(FlowParamKeys.MinArea, 120);
                using (FlowRunResult sourceRun = AppServices.FlowService.Run(
                    VisionFlowService.ResolveFlowImagePath(flow, imagePath), flow, project.Parameter, project.GetActiveRoi()))
                {
                    string firstMessage = sourceRun.Steps.Count > 0 ? sourceRun.Steps[0].Message ?? string.Empty : string.Empty;
                    check("图像源选图后可用节点图像执行", sourceRun.Success &&
                        firstMessage.Contains(Path.GetFileName(nodeImagePath)));
                }

                sourceNode.ImagePath = Path.Combine(AppPaths.DataDirectory, "selftest_missing_source.png");
                check("节点图像缺失回落工程图像", VisionFlowService.ResolveFlowImagePath(flow, imagePath) == imagePath);

                sourceNode.ImagePath = nodeImagePath;
                project.Flow = flow;
                AppServices.ProjectService.Save(project, projectPath);
                VisionProject reloadedSource = AppServices.ProjectService.Load(projectPath);
                FlowNode reloadedSourceNode = reloadedSource.Flow == null
                    ? null
                    : reloadedSource.Flow.Nodes.Find(n => n.Type == FlowNodeType.ImageSource);
                check("图像源选图随工程持久化", reloadedSourceNode != null &&
                                                  reloadedSourceNode.ImagePath == nodeImagePath);

                // 3.6) QuickBuild 扩展工具：图像转换 / 直方图 / 斑点 / 卡尺 / 圆查找 / 模板匹配
                VisionFlow scanFlow = new VisionFlow();
                FlowNode scanSource = scanFlow.AddNode(FlowNodeType.ImageSource, 60, 20);
                FlowNode scanConvert = scanFlow.AddNode(FlowNodeType.Convert, 60, 112);
                FlowNode scanHist = scanFlow.AddNode(FlowNodeType.Histogram, 60, 204);
                FlowNode scanBlob = scanFlow.AddNode(FlowNodeType.Blob, 60, 296);
                FlowNode scanCaliper = scanFlow.AddNode(FlowNodeType.Caliper, 60, 388);
                FlowNode scanCircle = scanFlow.AddNode(FlowNodeType.Circle, 60, 480);
                FlowNode scanPattern = scanFlow.AddNode(FlowNodeType.Pattern, 60, 572);
                FlowNode scanResult = scanFlow.AddNode(FlowNodeType.Result, 60, 664);

                string scanReason;
                bool scanChained = scanFlow.Connect(scanSource.Id, scanConvert.Id, out scanReason) &&
                                   scanFlow.Connect(scanConvert.Id, scanHist.Id, out scanReason) &&
                                   scanFlow.Connect(scanHist.Id, scanBlob.Id, out scanReason) &&
                                   scanFlow.Connect(scanBlob.Id, scanCaliper.Id, out scanReason) &&
                                   scanFlow.Connect(scanCaliper.Id, scanCircle.Id, out scanReason) &&
                                   scanFlow.Connect(scanCircle.Id, scanPattern.Id, out scanReason) &&
                                   scanFlow.Connect(scanPattern.Id, scanResult.Id, out scanReason);
                check("扩展工具连线成链", scanChained && scanFlow.GetChain().Count == 8);
                check("工具目录含新工具", FlowCatalog.AllTypes.Length == 13 &&
                                          FlowCatalog.GetShortCode(FlowNodeType.Pattern) == "PAT" &&
                                          FlowCatalog.GetTerminals(FlowNodeType.Caliper, TerminalDirection.Output).Length == 5);
                check("图像处理工具组", scanFlow.GetGroupName(scanConvert) == "图像处理" &&
                                        scanFlow.GetGroupName(scanHist) == "图像处理" &&
                                        scanFlow.Groups.Exists(g => g.Id == JobGroupKeys.ImageProc));

                // 结果判定改用新工具的输出端子：模板匹配得分 ≥ 0.7
                scanResult.SetText(FlowParamKeys.RuleMetric, JobMetricCatalog.LabelFromKey("match.score"));
                scanResult.SetText(FlowParamKeys.RuleOperator, JobRuleText.ToText(JobRuleOperator.GreaterOrEqual));
                scanResult.SetNumber(FlowParamKeys.RuleThreshold, 0.7);

                using (FlowRunResult scanRun = AppServices.FlowService.Run(imagePath, scanFlow, project.Parameter, project.GetActiveRoi()))
                {
                    check("扩展工具全部执行成功", scanRun.Success && scanRun.Steps.Count == 8);
                    check("图像转换输出平均灰度", scanRun.Values.ContainsKey("convert.mean") &&
                                                  scanRun.Values["convert.mean"] > 0);
                    check("直方图统计有输出", scanRun.Values.ContainsKey("hist.std") &&
                                                scanRun.Values["hist.std"] > 0 &&
                                                scanRun.Values["hist.max"] > 100);
                    check("斑点分析有结果", scanRun.Values.ContainsKey("blob.count") &&
                                             scanRun.Values["blob.count"] >= 1 &&
                                             scanRun.Values["blob.areaMax"] > 1000);
                    check("卡尺测距约 20 mm", scanRun.Values.ContainsKey("caliper.width") &&
                                               Math.Abs(scanRun.Values["caliper.width"] - 20.0) < 1.5 &&
                                               scanRun.Values["caliper.count"] >= 2);
                    check("圆查找输出圆心半径", scanRun.Values.ContainsKey("circle.radius") &&
                                                scanRun.Values["circle.radius"] > 40 &&
                                                scanRun.Values.ContainsKey("circle.centerX"));
                    check("模板匹配得分高", scanRun.Values.ContainsKey("match.score") &&
                                             scanRun.Values["match.score"] > 0.8);
                    check("新指标参与 Job 判定", scanRun.Verdict == JobVerdict.Pass &&
                                                 HasStep(scanRun, "结果判定", "匹配得分"));

                    string scanImage = Path.Combine(AppPaths.DataDirectory, "selftest_tools.png");
                    AppServices.VisionService.SaveBitmap(scanRun.FinalImage, scanImage);
                    check("扩展工具栏结果图已保存", File.Exists(scanImage));

                    // 3.6.1) 每个工具的分析图互不干扰：上游计数画的圈与字不能出现在下游尺寸工具的图上
                    check("每步都缓存独立分析图", scanRun.Steps.Count == 8 &&
                                                  scanRun.Steps.All(s => s.Image != null) &&
                                                  scanRun.Steps.Select(s => s.Image).Distinct().Count() == 8);
                }

                // 3.6.2) 同一张图跑“图源→计数→尺寸”与“图源→尺寸”，尺寸工具的分析图应完全一致（说明没有叠加）
                using (FlowRunResult stackRun = AppServices.FlowService.Run(
                    imagePath, BuildStackFlow(true), project.Parameter, project.GetActiveRoi()))
                using (FlowRunResult plainRun = AppServices.FlowService.Run(
                    imagePath, BuildStackFlow(false), project.Parameter, project.GetActiveRoi()))
                {
                    System.Drawing.Bitmap stacked = stackRun.Steps.Find(s => s.NodeType == FlowNodeType.Dimension)?.Image;
                    System.Drawing.Bitmap plain = plainRun.Steps.Find(s => s.NodeType == FlowNodeType.Dimension)?.Image;
                    check("分析图不叠加上游标注", BitmapEquals(stacked, plain));
                    check("上游工具图仍带自己的标注", !BitmapEquals(
                        stackRun.Steps.Find(s => s.NodeType == FlowNodeType.Count)?.Image, plain));

                    string stackImage = Path.Combine(AppPaths.DataDirectory, "selftest_tool_stack.png");
                    AppServices.VisionService.SaveBitmap(stacked, stackImage);
                }

                // 卡尺参数可调：把梯度阈值提到最高仍能找到边缘（参数确实被读取并生效）
                scanCaliper.SetNumber(FlowParamKeys.EdgeThreshold, 120);
                using (FlowRunResult caliperRun = AppServices.FlowService.Run(
                    imagePath, scanFlow, project.Parameter, project.GetActiveRoi()))
                {
                    check("卡尺参数生效", caliperRun.Values.ContainsKey("caliper.width") &&
                                          Math.Abs(caliperRun.Values["caliper.width"] - 20.0) < 1.5);
                }

                scanCaliper.SetNumber(FlowParamKeys.EdgeThreshold, 40);

                // 模板来自文件：从测试图中央裁一块模板，匹配应仍然高分并显示模板文件名
                string templatePath = Path.Combine(AppPaths.DataDirectory, "selftest_template.png");
                using (Mat templateSource = Cv2.ImRead(imagePath, ImreadModes.Grayscale))
                using (Mat templateCrop = new Mat(templateSource, new Rect(280, 210, 240, 180)))
                {
                    Cv2.ImWrite(templatePath, templateCrop);
                }

                scanPattern.SetText(FlowParamKeys.TemplatePath, templatePath);
                using (FlowRunResult templateRun = AppServices.FlowService.Run(
                    imagePath, scanFlow, project.Parameter, project.GetActiveRoi()))
                {
                    check("模板文件匹配生效", templateRun.Values.ContainsKey("match.score") &&
                                              templateRun.Values["match.score"] > 0.8 &&
                                              HasStep(templateRun, "模板匹配", "selftest_template.png"));
                }

                scanPattern.SetText(FlowParamKeys.TemplatePath, string.Empty);

                // 4) 检测记录持久化 + 统计 + 导出
                AppServices.RecordService.Append(AnalysisRecord.FromResult(project.Id, project.Name, result));
                IList<AnalysisRecord> records = AppServices.RecordService.Query(project.Id, DateTime.Today, DateTime.Now, false);
                check("记录已持久化", records.Count >= 1);

                RecordSummary summary = AppServices.RecordService.Summarize(records);
                check("统计摘要正确", summary.Total == records.Count && summary.OkCount + summary.NgCount == summary.Total);

                string csvPath = Path.Combine(AppPaths.DataDirectory, "selftest_records.csv");
                int exported = AppServices.RecordService.ExportCsv(records, csvPath);
                check("导出 CSV", exported == records.Count && File.Exists(csvPath));

                // 5) 工程重新载入（模拟“导入工程”）
                VisionProject reloaded = AppServices.ProjectService.Load(projectPath);
                check("工程重新载入一致", reloaded.Name == project.Name && reloaded.Id == project.Id &&
                                          reloaded.Parameter.Threshold == project.Parameter.Threshold &&
                                          reloaded.Rois.Count == project.Rois.Count &&
                                          reloaded.Flow != null && reloaded.Flow.Nodes.Count == flow.Nodes.Count);

                // 6) 应用向导（Application Wizard）：分步生成 → 保存 → 载入 → 执行
                ApplicationWizardViewModel emptyWizard = new ApplicationWizardViewModel();
                check("向导未选图不能前进", !emptyWizard.GoNext());

                ApplicationWizardViewModel wizard = new ApplicationWizardViewModel
                {
                    ImagePath = imagePath,
                    ToolType = FlowNodeType.Dimension,
                    SelectedMetricLabel = JobMetricCatalog.LabelFromKey("dimension.width"),
                    SelectedOperator = "≥",
                    Threshold = 1,
                    ProjectName = "向导自检工程",
                    AutoAppendRecord = false
                };

                check("向导步骤数", wizard.StepCount == 6 && wizard.CurrentStep == 0);
                check("向导可前进", wizard.GoNext() && wizard.CurrentStep == 1);

                VisionProject wizardProject = wizard.BuildProject();
                check("向导生成三段流程", wizardProject.Flow.Nodes.Count == 3 && wizardProject.Flow.Links.Count == 2 &&
                                            wizardProject.Flow.Nodes.Exists(n => n.Type == FlowNodeType.ImageSource) &&
                                            wizardProject.Flow.Nodes.Exists(n => n.Type == FlowNodeType.Result));
                check("向导写入 ROI 与 Job", wizardProject.Rois.Count == 1 && wizardProject.Job != null &&
                                            wizardProject.Job.Name == wizard.JobName);

                string wizardPath = wizard.Generate();
                check("向导保存并打开工程", !string.IsNullOrWhiteSpace(wizardPath) && File.Exists(wizardPath));

                VisionFlow wizardFlow = wizardProject.Flow;
                using (FlowRunResult wizardRun = AppServices.FlowService.Run(
                    imagePath, wizardFlow, wizardProject.Parameter, wizardProject.GetActiveRoi()))
                {
                    check("向导工程可执行且判定 PASS", wizardRun.Success && wizardRun.Verdict == JobVerdict.Pass &&
                        wizardRun.Steps.Count == 3);
                }

                AppServices.JobService.ResetStatistics();
                check("Job 统计可清零", AppServices.JobService.Statistics.TotalCount == 0 &&
                                          AppServices.JobService.Statistics.LastVerdict == JobVerdict.Unknown);

                lines.Add(string.Format("指标：均值 {0:F2} / 对比度 {1:F2} / 轮廓 {2} / 宽度 {3:F2}mm / 评分 {4:F1} / {5}",
                    result.Metrics.Mean, result.Metrics.StdDev, result.Metrics.ContourCount,
                    result.Metrics.RectWidthMm, result.Metrics.Score, result.Metrics.IsOk ? "OK" : "NG"));
            }
            catch (Exception ex)
            {
                failures++;
                lines.Add("[FAIL] 自检异常：" + ex);
            }
            finally
            {
                if (result != null)
                {
                    result.Dispose();
                }
            }

            lines.Add(failures == 0 ? "自检结果：全部通过" : "自检结果：" + failures + " 项失败");

            string report = Path.Combine(AppPaths.DataDirectory, "selftest_report.txt");
            try
            {
                File.WriteAllText(report, string.Join(Environment.NewLine, lines.ToArray()), new UTF8Encoding(true));
            }
            catch (Exception)
            {
            }

            foreach (string line in lines)
            {
                Console.WriteLine(line);
            }

            return failures == 0 ? 0 : 1;
        }

        /// <summary>构造“图像源 →（可选计数）→ 尺寸测量”的小流程，用来验证各工具分析图是否互相污染。</summary>
        private static VisionFlow BuildStackFlow(bool withCount)
        {
            VisionFlow flow = new VisionFlow();
            FlowNode source = flow.AddNode(FlowNodeType.ImageSource, 60, 20);
            string reason;
            FlowNode dimension;
            if (withCount)
            {
                FlowNode count = flow.AddNode(FlowNodeType.Count, 60, 112);
                dimension = flow.AddNode(FlowNodeType.Dimension, 60, 204);
                flow.Connect(source.Id, count.Id, out reason);
                flow.Connect(count.Id, dimension.Id, out reason);
            }
            else
            {
                dimension = flow.AddNode(FlowNodeType.Dimension, 60, 112);
                flow.Connect(source.Id, dimension.Id, out reason);
            }

            return flow;
        }

        /// <summary>按 PNG 字节比较两张位图（用于证明两张结果图是否一致）。</summary>
        private static bool BitmapEquals(System.Drawing.Bitmap left, System.Drawing.Bitmap right)
        {
            if (left == null || right == null)
            {
                return false;
            }

            using (MemoryStream leftStream = new MemoryStream())
            using (MemoryStream rightStream = new MemoryStream())
            {
                left.Save(leftStream, ImageFormat.Png);
                right.Save(rightStream, ImageFormat.Png);
                return leftStream.ToArray().SequenceEqual(rightStream.ToArray());
            }
        }

        private static bool HasStep(FlowRunResult run, string titleKeyword, string messageKeyword)
        {
            foreach (FlowStepResult step in run.Steps)
            {
                string message = step.Message ?? string.Empty;
                if (step.Title != null && step.Title.Contains(titleKeyword) && message.Contains(messageKeyword))
                {
                    return true;
                }
            }

            return false;
        }

        /// <summary>生成一张模拟工业检测图（灰度背景 + 亮块 + 暗圆孔 + 基准线）。</summary>
        public static void CreateTestImage(string path)
        {
            using (Mat image = new Mat(600, 800, MatType.CV_8UC1, new Scalar(55)))
            {
                Cv2.Rectangle(image, new Rect(150, 120, 400, 300), new Scalar(205), -1);
                Cv2.Circle(image, new Point(350, 270), 90, new Scalar(65), -1);
                Cv2.Rectangle(image, new Rect(430, 150, 80, 60), new Scalar(245), -1);
                Cv2.Line(image, new Point(160, 400), new Point(540, 400), new Scalar(120), 3);
                Cv2.ImWrite(path, image);
            }
        }
    }
}
