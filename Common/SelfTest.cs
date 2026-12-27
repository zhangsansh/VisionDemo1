using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using OpenCvSharp;
using VisionDemo1.BLL;
using VisionDemo1.Models;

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

                // 3.1) 可视化流程：五类功能节点 + 连线 + 执行
                VisionFlow flow = VisionFlow.CreateDefault();
                check("示例流程结构", flow.Nodes.Count == 6 && flow.Links.Count == 5 && flow.GetChain().Count == 6);

                string rejectReason;
                bool rejectDuplicate = !flow.Connect(flow.Nodes[0].Id, flow.Nodes[2].Id, out rejectReason);

                FlowRunResult flowRun = AppServices.FlowService.Run(imagePath, flow, project.Parameter, project.GetActiveRoi());
                check("流程执行成功", flowRun.Success && flowRun.Steps.Count == 6);
                check("流程输出图生成", flowRun.FinalImage != null && flowRun.FinalImage.Width > 0);
                check("连线规则校验", rejectDuplicate);
                check("计数节点有结果", HasStep(flowRun, "计数", "目标"));
                check("缺陷节点有结果", HasStep(flowRun, "缺陷", "缺陷"));
                check("尺寸节点有结果", HasStep(flowRun, "尺寸", "mm"));
                check("定位节点有结果", HasStep(flowRun, "定位", "px"));
                check("识别节点有结果", HasStep(flowRun, "识别", "目标"));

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
