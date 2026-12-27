using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using OpenCvSharp;
using VisionDemo1.Models;
using Point = OpenCvSharp.Point;
using Size = OpenCvSharp.Size;

namespace VisionDemo1.BLL
{
    /// <summary>可视化流程执行服务契约。</summary>
    public interface IVisionFlowService
    {
        /// <summary>按流程连线顺序执行整条视觉分析链。</summary>
        FlowRunResult Run(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi);

        /// <summary>
        /// 执行流程的一部分：
        /// <paramref name="onlyNode"/> = false 时执行“起点 → endNodeId”的链路；
        /// = true 时只执行 endNodeId 这一个工具（自动补一个输入图像源）。
        /// </summary>
        FlowRunResult RunSegment(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi,
            string endNodeId, bool onlyNode);
    }

    /// <summary>
    /// 视觉流程业务：把画布上的节点串成一条图像处理链，逐节点执行并输出标注图。
    /// 五类功能节点（计数 / 缺陷 / 尺寸 / 定位 / 识别）全部基于 OpenCV 实现，
    /// 视图层只拿到最终位图与文字结果，不接触任何 OpenCV 类型。
    /// </summary>
    public class VisionFlowService : IVisionFlowService
    {
        /// <summary>缺陷判定的面积上限比例（占图像面积），用于排除整块背景轮廓。</summary>
        private const double DefectMaxAreaRatio = 0.02;

        public FlowRunResult Run(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi)
        {
            if (flow == null)
            {
                throw new ArgumentNullException("flow");
            }

            string invalid;
            if (!flow.Validate(out invalid))
            {
                throw new InvalidOperationException(invalid);
            }

            // 图像源节点可单独“选择图像”，优先于工程配置的图像
            string effectivePath = ResolveFlowImagePath(flow, imagePath);
            if (string.IsNullOrWhiteSpace(effectivePath) || !File.Exists(effectivePath))
            {
                throw new FileNotFoundException("待分析图像不存在：" + effectivePath, effectivePath);
            }

            AlgorithmParameter p = parameter == null ? new AlgorithmParameter() : parameter;
            List<FlowNode> chain = flow.GetChain();
            FlowRunResult result = new FlowRunResult();
            Stopwatch total = Stopwatch.StartNew();
            flow.ResetRunState();

            // Job 汇总输出值：上游节点写端子，结果判定节点从这里读取（对应 VisionPro 的 Terminal 连值）
            Dictionary<string, double> jobValues = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);

            using (Mat raw = Cv2.ImRead(effectivePath, ImreadModes.Unchanged))
            {
                if (raw.Empty())
                {
                    throw new InvalidOperationException("图像解码失败，请确认文件格式：" + Path.GetFileName(effectivePath));
                }

                using (Mat bgr = ToBgr(raw))
                {
                    // ROI 由“图像源”节点按自身参数决定是否裁剪，便于在属性面板里开关
                    // current：只参与计算的干净像素流，从不写入任何标注/文字，
                    //          保证下游工具的阈值分割、找边、匹配不被上游画出来的线框和文字干扰
                    Mat current = bgr.Clone();
                    // drawBase：与 current 同尺寸、同通道的无标注底图，检测类工具只在这张图上画自己的结果，
                    //           于是“每个工具的分析图”只包含本工具自己的标注，不会层层叠加、文字重叠
                    Mat drawBase = current.Clone();
                    Bitmap finalImage = null;
                    try
                    {
                        foreach (FlowNode node in chain)
                        {
                            FlowStepResult step = new FlowStepResult
                            {
                                NodeId = node.Id,
                                NodeType = node.Type,
                                Title = string.IsNullOrWhiteSpace(node.Title) ? FlowCatalog.GetTitle(node.Type) : node.Title,
                                GroupName = flow.GetGroupName(node),
                                Succeeded = true
                            };

                            Stopwatch watch = Stopwatch.StartNew();
                            try
                            {
                                Mat display;
                                if (FlowCatalog.IsImageTransform(node.Type))
                                {
                                    // 变换类工具（图像源裁 ROI、图像转换）：输出本身就是干净图，直接作为下游输入
                                    Mat transformed = ExecuteNode(node, current, p, roi, step, jobValues);
                                    if (transformed != null && !ReferenceEquals(transformed, current))
                                    {
                                        current.Dispose();
                                        current = transformed;
                                    }

                                    drawBase.Dispose();
                                    drawBase = current.Clone();
                                    display = current;
                                }
                                else
                                {
                                    // 检测类工具：在无标注底图上画自己的标注 → 本工具分析图只有自己的一份数据
                                    display = ExecuteNode(node, drawBase, p, roi, step, jobValues);
                                }

                                watch.Stop();
                                step.ElapsedMs = watch.ElapsedMilliseconds;

                                // 每个工具的分析图缓存进步骤结果（FlowStepResult.Image），点哪个工具看哪张图
                                step.Image = MatToBitmap(display);
                                if (finalImage != null)
                                {
                                    finalImage.Dispose();
                                }

                                finalImage = new Bitmap(step.Image);

                                if (!ReferenceEquals(display, current) && !ReferenceEquals(display, drawBase))
                                {
                                    display.Dispose();
                                }
                            }
                            catch (Exception ex)
                            {
                                watch.Stop();
                                step.ElapsedMs = watch.ElapsedMilliseconds;
                                step.Succeeded = false;
                                step.Message = "执行失败：" + ex.Message;
                                node.RunState = NodeRunState.Failed;
                                node.RunMessage = step.Message;
                                node.ElapsedMs = step.ElapsedMs;
                                MergeValues(step, jobValues, result);
                                step.Image = MatToBitmap(drawBase);
                                result.Steps.Add(step);
                                break;
                            }

                            MergeValues(step, jobValues, result);
                            node.RunState = step.Succeeded ? NodeRunState.Success : NodeRunState.Failed;
                            node.RunMessage = step.Message;
                            node.ElapsedMs = step.ElapsedMs;
                            result.Steps.Add(step);
                        }

                        total.Stop();
                        result.ElapsedMs = total.ElapsedMilliseconds;
                        result.Success = true;
                        foreach (FlowStepResult step in result.Steps)
                        {
                            if (!step.Succeeded)
                            {
                                result.Success = false;
                                break;
                            }
                        }

                        ApplyJobVerdict(result);

                        // 流程最终图 = 最后一个工具自己的分析图（不再是把所有工具标注叠在一起的那张）
                        result.FinalImage = finalImage ?? MatToBitmap(current);
                        finalImage = null;
                        result.Message = BuildSummary(result);
                        return result;
                    }
                    finally
                    {
                        if (finalImage != null)
                        {
                            finalImage.Dispose();
                        }

                        drawBase.Dispose();
                        current.Dispose();
                    }
                }
            }
        }

        /// <summary>
        /// 解析流程实际使用的图像：优先取“图像源”节点上单独选择的图像，
        /// 未设置或文件已不存在时回落到工程配置的图像。
        /// </summary>
        public static string ResolveFlowImagePath(VisionFlow flow, string projectImagePath)
        {
            if (flow != null && flow.Nodes != null)
            {
                foreach (FlowNode node in flow.Nodes)
                {
                    if (node.Type == FlowNodeType.ImageSource && !string.IsNullOrWhiteSpace(node.ImagePath) &&
                        File.Exists(node.ImagePath))
                    {
                        return node.ImagePath;
                    }
                }
            }

            return projectImagePath;
        }

        /// <summary>“只运行选中工具”时补的合成图像源节点 Id（不属于工程流程）。</summary>
        public const string SyntheticSourceId = "__input__";

        /// <summary>
        /// 执行流程的一部分。“运行单个流程”= 起点到选中节点的链路；“运行选中工具”= 只有选中节点。
        /// 节点按 Id 复制执行，执行结果由调用方按 Id 回写到原节点，因此不会影响流程结构。
        /// </summary>
        public FlowRunResult RunSegment(string imagePath, VisionFlow flow, AlgorithmParameter parameter, RoiRegion roi,
            string endNodeId, bool onlyNode)
        {
            if (flow == null)
            {
                throw new ArgumentNullException("flow");
            }

            VisionFlow segment = BuildSegment(flow, endNodeId, onlyNode);
            if (segment == null)
            {
                throw new InvalidOperationException(onlyNode
                    ? "选中的工具节点不存在，请先在画布上选择一个工具。"
                    : "选中的工具不在主流程链上：请先用连线把它接入流程，或改用“运行选中工具”。");
            }

            return Run(imagePath, segment, parameter, roi);
        }

        /// <summary>按需裁出子流程（节点为深拷贝，保留原 Id）。</summary>
        private static VisionFlow BuildSegment(VisionFlow flow, string endNodeId, bool onlyNode)
        {
            FlowNode end = flow.Find(endNodeId);
            if (end == null)
            {
                return null;
            }

            VisionFlow segment = new VisionFlow();
            if (onlyNode)
            {
                FlowNode source = new FlowNode
                {
                    Id = SyntheticSourceId,
                    Type = FlowNodeType.ImageSource,
                    Title = "输入图像",
                    X = 20,
                    Y = 40
                };
                source.SetBool(FlowParamKeys.UseRoi, false);

                FlowNode copy = end.Clone();
                copy.X = 180;
                copy.Y = 40;
                segment.Nodes.Add(source);
                segment.Nodes.Add(copy);
                segment.Links.Add(new FlowLink { FromId = source.Id, ToId = copy.Id });
                return segment;
            }

            List<FlowNode> chain = flow.GetChain();
            int index = chain.FindIndex(n => n.Id == endNodeId);
            if (index < 0)
            {
                return null;
            }

            for (int i = 0; i <= index; i++)
            {
                FlowNode copy = chain[i].Clone();
                segment.Nodes.Add(copy);
                if (i > 0)
                {
                    segment.Links.Add(new FlowLink { FromId = chain[i - 1].Id, ToId = copy.Id });
                }
            }

            return segment;
        }

        private static string BuildSummary(FlowRunResult result)
        {
            int ok = 0;
            foreach (FlowStepResult step in result.Steps)
            {
                if (step.Succeeded)
                {
                    ok++;
                }
            }

            string verdict = result.Verdict == JobVerdict.Pass
                ? "PASS"
                : (result.Verdict == JobVerdict.Fail ? "FAIL" : "未判定");
            return string.Format("流程执行完成：{0}/{1} 步成功，判定 {2}，总耗时 {3} ms",
                ok, result.Steps.Count, verdict, result.ElapsedMs);
        }

        /// <summary>把某一步的输出端子值汇总进 Job 值表（后面节点同名键覆盖前面的）。</summary>
        private static void MergeValues(FlowStepResult step, Dictionary<string, double> jobValues, FlowRunResult result)
        {
            foreach (KeyValuePair<string, double> pair in step.Values)
            {
                if (string.IsNullOrWhiteSpace(pair.Key))
                {
                    continue;
                }

                jobValues[pair.Key] = pair.Value;
                result.Values[pair.Key] = pair.Value;
            }
        }

        /// <summary>
        /// 汇总 Job 判定：任何一个步骤失败即 FAIL；否则以最后一个“结果判定”节点的结论为准，
        /// 流程里没有结果判定节点时，全部步骤成功即 PASS。
        /// </summary>
        private static void ApplyJobVerdict(FlowRunResult result)
        {
            bool anyFailed = false;
            FlowStepResult lastResultStep = null;
            foreach (FlowStepResult step in result.Steps)
            {
                if (!step.Succeeded)
                {
                    anyFailed = true;
                }

                if (step.NodeType == FlowNodeType.Result)
                {
                    lastResultStep = step;
                }
            }

            if (anyFailed)
            {
                result.Verdict = JobVerdict.Fail;
                result.VerdictMessage = lastResultStep != null
                    ? "判定 FAIL：存在失败步骤 ｜ " + lastResultStep.Message
                    : "判定 FAIL：存在失败步骤";
                return;
            }

            if (lastResultStep != null)
            {
                result.Verdict = lastResultStep.Succeeded ? JobVerdict.Pass : JobVerdict.Fail;
                result.VerdictMessage = lastResultStep.Message;
                return;
            }

            result.Verdict = JobVerdict.Pass;
            result.VerdictMessage = "判定 PASS：未配置结果判定节点，全部步骤成功";
        }

        #region 节点执行

        /// <summary>执行单个节点，结果文字写入 step，返回新的输出图像。节点参数全部取自 FlowNode。</summary>
        private Mat ExecuteNode(FlowNode node, Mat input, AlgorithmParameter p, RoiRegion roi, FlowStepResult step,
            IDictionary<string, double> jobValues)
        {
            switch (node.Type)
            {
                case FlowNodeType.ImageSource:
                    return ExecuteImageSource(node, input, roi, step);
                case FlowNodeType.Count:
                    return ExecuteCount(node, input, step);
                case FlowNodeType.Defect:
                    return ExecuteDefect(node, input, step);
                case FlowNodeType.Dimension:
                    return ExecuteDimension(node, input, p, step);
                case FlowNodeType.Locate:
                    return ExecuteLocate(node, input, p, step);
                case FlowNodeType.Recognize:
                    return ExecuteRecognize(node, input, p, step);
                case FlowNodeType.Convert:
                    return ExecuteConvert(node, input, step);
                case FlowNodeType.Histogram:
                    return ExecuteHistogram(node, input, step);
                case FlowNodeType.Blob:
                    return ExecuteBlob(node, input, step);
                case FlowNodeType.Caliper:
                    return ExecuteCaliper(node, input, p, step);
                case FlowNodeType.Circle:
                    return ExecuteCircle(node, input, step);
                case FlowNodeType.Pattern:
                    return ExecutePattern(node, input, step);
                case FlowNodeType.Result:
                    return ExecuteResult(node, input, step, jobValues);
                default:
                    step.Message = "未知节点类型，已透传图像";
                    return input.Clone();
            }
        }

        private Mat ExecuteImageSource(FlowNode node, Mat input, RoiRegion roi, FlowStepResult step)
        {
            bool useRoi = node.GetBool(FlowParamKeys.UseRoi);
            string sourceTag = string.IsNullOrWhiteSpace(node.ImagePath)
                ? "工程图像"
                : Path.GetFileName(node.ImagePath);

            step.SetValue("image.width", input.Width);
            step.SetValue("image.height", input.Height);

            if (!useRoi || roi == null || roi.Width <= 0 || roi.Height <= 0)
            {
                step.Message = string.Format("图像源（{0}）：整图 {1}×{2} px，{3} 通道",
                    sourceTag, input.Width, input.Height, input.Channels());
                return input.Clone();
            }

            Rect rect = ResolveRoi(roi, input.Width, input.Height);
            Mat cropped = new Mat(input, rect).Clone();
            step.Message = string.Format("图像源（{0}）：ROI ({1},{2}) {3}×{4} px",
                sourceTag, rect.X, rect.Y, rect.Width, rect.Height);
            return cropped;
        }

        private Mat ExecuteCount(FlowNode node, Mat input, FlowStepResult step)
        {
            int threshold = (int)node.GetNumber(FlowParamKeys.Threshold);
            bool invert = node.GetBool(FlowParamKeys.Invert);
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            int openKernel = (int)node.GetNumber(FlowParamKeys.OpenKernel);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, threshold, invert, 3))
            using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(MakeOdd(Math.Max(1, openKernel)), MakeOdd(Math.Max(1, openKernel)))))
            using (Mat clean = new Mat())
            {
                Cv2.MorphologyEx(binary, clean, MorphTypes.Open, kernel);

                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(clean, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                int index = 0;
                foreach (Point[] contour in contours)
                {
                    if (Cv2.ContourArea(contour) < Math.Max(0, minArea))
                    {
                        continue;
                    }

                    index++;
                    Cv2.DrawContours(canvas, new[] { contour }, -1, new Scalar(0, 200, 0), 2);
                    Rect box = Cv2.BoundingRect(contour);
                    Cv2.PutText(canvas, "#" + index, new Point(box.X, Math.Max(14, box.Y - 4)),
                        HersheyFonts.HersheySimplex, 0.5, new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);
                }

                step.Message = index == 0
                    ? "计数：未检测到目标（请检查阈值 / 最小面积）"
                    : string.Format("计数：{0} 个目标（阈值 {1}，面积 ≥ {2:F0} px²）", index, threshold, Math.Max(0, minArea));
                step.SetValue("count.total", index);
                DrawBanner(canvas, "COUNT " + index, new Scalar(0, 150, 0));
            }

            return canvas;
        }

        private Mat ExecuteDefect(FlowNode node, Mat input, FlowStepResult step)
        {
            int edgeLow = (int)node.GetNumber(FlowParamKeys.EdgeLow);
            int edgeHigh = (int)node.GetNumber(FlowParamKeys.EdgeHigh);
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            double maxArea = node.GetNumber(FlowParamKeys.MaxArea);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat edges = new Mat())
            {
                Cv2.Canny(gray, edges, Clamp(edgeLow, 1, 255), Clamp(edgeHigh, 2, 255));
                using (Mat kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(3, 3)))
                using (Mat closed = new Mat())
                {
                    Cv2.MorphologyEx(edges, closed, MorphTypes.Close, kernel);

                    Point[][] contours;
                    HierarchyIndex[] hierarchy;
                    Cv2.FindContours(closed, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                    double limit = maxArea > 0
                        ? maxArea
                        : Math.Max(minArea * 20, input.Width * input.Height * DefectMaxAreaRatio);
                    int defects = 0;
                    foreach (Point[] contour in contours)
                    {
                        double area = Cv2.ContourArea(contour);
                        if (area < Math.Max(1, minArea) || area > limit)
                        {
                            continue;
                        }

                        defects++;
                        Rect box = Cv2.BoundingRect(contour);
                        Cv2.Rectangle(canvas, box, new Scalar(0, 0, 255), 2);
                        Cv2.PutText(canvas, "D" + defects, new Point(box.X, Math.Max(14, box.Y - 4)),
                            HersheyFonts.HersheySimplex, 0.45, new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);
                    }

                    step.Message = defects == 0
                        ? "缺陷：未发现异常区域（判定合格）"
                        : string.Format("缺陷：{0} 处可疑区域（面积 {1:F0}~{2:F0} px²）", defects, Math.Max(1, minArea), limit);
                    step.SetValue("defect.count", defects);
                    DrawBanner(canvas, defects == 0 ? "DEFECT NG-FREE" : "DEFECT " + defects,
                        defects == 0 ? new Scalar(0, 150, 0) : new Scalar(0, 0, 220));
                }
            }

            return canvas;
        }

        private Mat ExecuteDimension(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, p))
            {
                Point[] largest = FindLargestContour(binary, minArea);
                if (largest == null)
                {
                    step.Succeeded = false;
                    step.Message = "尺寸：未找到有效轮廓（请调小最小面积或检查阈值）";
                    DrawBanner(canvas, "SIZE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                double pixel = node.GetNumber(FlowParamKeys.PixelSize);
                if (pixel <= 0)
                {
                    pixel = p.PixelSizeMm;
                }

                RotatedRect box = Cv2.MinAreaRect(largest);
                Point2f[] corners = box.Points();
                for (int i = 0; i < corners.Length; i++)
                {
                    Point a = new Point((int)corners[i].X, (int)corners[i].Y);
                    Point b = new Point((int)corners[(i + 1) % corners.Length].X, (int)corners[(i + 1) % corners.Length].Y);
                    Cv2.Line(canvas, a, b, new Scalar(0, 215, 255), 2);
                }

                double widthMm = box.Size.Width * pixel;
                double heightMm = box.Size.Height * pixel;
                string label = string.Format("W {0:F2}mm  H {1:F2}mm", widthMm, heightMm);
                Point textPos = new Point((int)Math.Max(2, box.Center.X - 90), (int)Math.Max(16, box.Center.Y));
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 0, 0), 3, LineTypes.AntiAlias);
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 215, 255), 1, LineTypes.AntiAlias);

                step.Message = string.Format("尺寸：{0:F2} mm × {1:F2} mm（{2:F3} mm/px）",
                    widthMm, heightMm, pixel);
                step.SetValue("dimension.width", widthMm);
                step.SetValue("dimension.height", heightMm);
                DrawBanner(canvas, string.Format("SIZE {0:F1}x{1:F1}mm", widthMm, heightMm), new Scalar(120, 90, 0));
            }

            return canvas;
        }

        private Mat ExecuteLocate(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            bool showAxis = node.GetBool(FlowParamKeys.ShowAxis);
            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, p))
            {
                Point[] largest = FindLargestContour(binary, minArea);
                if (largest == null)
                {
                    step.Succeeded = false;
                    step.Message = "定位：未找到有效目标（请调小最小面积或检查阈值）";
                    DrawBanner(canvas, "LOCATE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                Moments moments = Cv2.Moments(largest);
                if (moments.M00 <= 0)
                {
                    step.Succeeded = false;
                    step.Message = "定位：目标面积异常，无法计算质心";
                    DrawBanner(canvas, "LOCATE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                double cx = moments.M10 / moments.M00;
                double cy = moments.M01 / moments.M00;
                RotatedRect box = Cv2.MinAreaRect(largest);
                double angle = NormalizeAngle(box.Angle);
                Point center = new Point((int)cx, (int)cy);

                Cv2.DrawMarker(canvas, center, new Scalar(0, 0, 255), MarkerTypes.Cross, 26, 2);
                Cv2.Circle(canvas, center, 24, new Scalar(0, 0, 255), 1);
                if (showAxis)
                {
                    Cv2.Line(canvas, new Point(0, center.Y), new Point(canvas.Width - 1, center.Y), new Scalar(200, 200, 200), 1);
                    Cv2.Line(canvas, new Point(center.X, 0), new Point(center.X, canvas.Height - 1), new Scalar(200, 200, 200), 1);
                }

                string label = string.Format("X {0:F1}  Y {1:F1}  A {2:F1}", cx, cy, angle);
                Point textPos = new Point(8, Math.Max(18, center.Y - 30));
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 0, 0), 3, LineTypes.AntiAlias);
                Cv2.PutText(canvas, label, textPos, HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 0, 255), 1, LineTypes.AntiAlias);

                step.Message = string.Format("定位：中心 ({0:F1}, {1:F1}) px，角度 {2:F1}°", cx, cy, angle);
                step.SetValue("locate.x", cx);
                step.SetValue("locate.y", cy);
                step.SetValue("locate.angle", angle);
                DrawBanner(canvas, string.Format("LOCATE {0:F0},{1:F0} {2:F1}deg", cx, cy, angle), new Scalar(140, 90, 90));
            }

            return canvas;
        }

        private Mat ExecuteRecognize(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            double epsilonPercent = node.GetNumber(FlowParamKeys.EpsilonPercent);
            double circularityLimit = node.GetNumber(FlowParamKeys.Circularity);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, p))
            {
                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

                int total = 0;
                int circles = 0;
                int rectangles = 0;
                int triangles = 0;
                int polygons = 0;

                foreach (Point[] contour in contours)
                {
                    double area = Cv2.ContourArea(contour);
                    if (area < Math.Max(0, minArea))
                    {
                        continue;
                    }

                    total++;
                    double perimeter = Cv2.ArcLength(contour, true);
                    double circularity = perimeter <= 0 ? 0 : 4 * Math.PI * area / (perimeter * perimeter);
                    Point[] approx = Cv2.ApproxPolyDP(contour, epsilonPercent / 100.0 * perimeter, true);

                    string name;
                    if (circularity >= circularityLimit)
                    {
                        name = "CIRCLE";
                        circles++;
                    }
                    else if (approx.Length == 3)
                    {
                        name = "TRIANGLE";
                        triangles++;
                    }
                    else if (approx.Length == 4)
                    {
                        name = "RECT";
                        rectangles++;
                    }
                    else
                    {
                        name = "POLYGON";
                        polygons++;
                    }

                    Cv2.DrawContours(canvas, new[] { contour }, -1, new Scalar(255, 128, 0), 2);
                    Rect box = Cv2.BoundingRect(contour);
                    string tag = name + " #" + total;
                    Cv2.PutText(canvas, tag, new Point(box.X, Math.Max(14, box.Y - 4)),
                        HersheyFonts.HersheySimplex, 0.45, new Scalar(0, 80, 200), 1, LineTypes.AntiAlias);
                }

                step.Message = total == 0
                    ? "识别：未找到可判别目标（请调小最小面积）"
                    : string.Format("识别：共 {0} 个目标 —— 圆 {1}、矩形 {2}、三角形 {3}、多边形 {4}",
                        total, circles, rectangles, triangles, polygons);
                step.SetValue("recognize.total", total);
                step.SetValue("recognize.circle", circles);
                DrawBanner(canvas, string.Format("RECOG C{0} R{1} T{2} P{3}", circles, rectangles, triangles, polygons),
                    new Scalar(140, 60, 120));
            }

            return canvas;
        }

        #region QuickBuild 扩展工具（图像转换 / 直方图 / 斑点 / 卡尺 / 圆查找 / 模板匹配）

        /// <summary>
        /// 图像转换（CogImageConvertTool）：灰度 / 反相 / 缩放，输出仍然是一张图像，
        /// 供下游工具使用；同时给出输出图的平均灰度端子，便于判定“图像是否过暗/过曝”。
        /// </summary>
        private Mat ExecuteConvert(FlowNode node, Mat input, FlowStepResult step)
        {
            string mode = node.GetText(FlowParamKeys.ConvertMode);
            Mat canvas;
            string tag;

            if (mode == "转灰度")
            {
                using (Mat gray = ToGray(input))
                {
                    canvas = new Mat();
                    Cv2.CvtColor(gray, canvas, ColorConversionCodes.GRAY2BGR);
                }

                tag = "GRAY";
            }
            else if (mode == "反相")
            {
                using (Mat gray = ToGray(input))
                using (Mat inverted = new Mat())
                {
                    Cv2.BitwiseNot(gray, inverted);
                    canvas = new Mat();
                    Cv2.CvtColor(inverted, canvas, ColorConversionCodes.GRAY2BGR);
                }

                tag = "INVERT";
            }
            else if (mode == "缩放 50%" || mode == "缩放 200%")
            {
                double scale = mode == "缩放 50%" ? 0.5 : 2.0;
                canvas = new Mat();
                Cv2.Resize(input, canvas, new Size(), scale, scale,
                    scale < 1 ? InterpolationFlags.Area : InterpolationFlags.Linear);
                tag = scale < 1 ? "HALF" : "X2";
            }
            else
            {
                canvas = input.Clone();
                tag = "KEEP";
            }

            double mean;
            using (Mat gray = ToGray(canvas))
            {
                mean = Cv2.Mean(gray).Val0;
            }

            step.SetValue("image.width", canvas.Width);
            step.SetValue("image.height", canvas.Height);
            step.SetValue("convert.mean", mean);
            step.Message = string.Format("图像转换（{0}）：{1}×{2} px，平均灰度 {3:F1}",
                mode, canvas.Width, canvas.Height, mean);
            DrawBanner(canvas, string.Format("CONVERT {0} {1:F0}", tag, mean), new Scalar(130, 100, 40));
            return canvas;
        }

        /// <summary>
        /// 直方图统计（CogHistogramTool）：灰度均值 / 标准差 / 极值 + 峰值区间，
        /// 并在图上画一个迷你直方图，方便判断图像质量与阈值设定。
        /// </summary>
        private Mat ExecuteHistogram(FlowNode node, Mat input, FlowStepResult step)
        {
            int bins = Clamp((int)node.GetNumber(FlowParamKeys.Bins), 8, 256);
            Mat canvas = input.Clone();

            using (Mat gray = ToGray(input))
            using (Mat meanMat = new Mat())
            using (Mat stdMat = new Mat())
            using (Mat hist = new Mat())
            {
                Cv2.MeanStdDev(gray, meanMat, stdMat);
                double mean = meanMat.At<double>(0);
                double std = stdMat.At<double>(0);

                double minValue;
                double maxValue;
                Cv2.MinMaxLoc(gray, out minValue, out maxValue);

                Cv2.CalcHist(new[] { gray }, new[] { 0 }, new Mat(), hist, 1, new[] { bins },
                    new[] { new Rangef(0, 256) });
                Cv2.Normalize(hist, hist, 0, 1, NormTypes.MinMax);

                int peakBin = 0;
                double peakValue = 0;
                for (int i = 0; i < bins; i++)
                {
                    float v = hist.At<float>(i, 0);
                    if (v > peakValue)
                    {
                        peakValue = v;
                        peakBin = i;
                    }
                }

                int peakStart = peakBin * 256 / bins;
                int peakEnd = (peakBin + 1) * 256 / bins;

                step.SetValue("hist.mean", mean);
                step.SetValue("hist.std", std);
                step.SetValue("hist.min", minValue);
                step.SetValue("hist.max", maxValue);
                step.Message = string.Format("直方图：均值 {0:F1}，标准差 {1:F1}，灰度范围 {2:F0}–{3:F0}，峰值 {4}–{5}",
                    mean, std, minValue, maxValue, peakStart, peakEnd);

                if (canvas.Channels() == 3)
                {
                    DrawHistogramOverlay(canvas, hist, bins);
                }

                DrawBanner(canvas, string.Format("HIST {0:F0} SD{1:F0}", mean, std), new Scalar(90, 100, 40));
            }

            return canvas;
        }

        /// <summary>
        /// 斑点分析（CogBlobTool）：阈值分割后的连通斑点，按面积过滤，
        /// 输出数量与面积分布（最大值 / 平均值），并逐个描边标号。
        /// </summary>
        private Mat ExecuteBlob(FlowNode node, Mat input, FlowStepResult step)
        {
            int threshold = (int)node.GetNumber(FlowParamKeys.Threshold);
            double minArea = node.GetNumber(FlowParamKeys.MinArea);
            double maxArea = node.GetNumber(FlowParamKeys.MaxArea);
            bool invert = node.GetBool(FlowParamKeys.Invert);

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat binary = BuildBinary(gray, threshold, invert, 3))
            {
                Point[][] contours;
                HierarchyIndex[] hierarchy;
                Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External,
                    ContourApproximationModes.ApproxSimple);

                double limit = maxArea > 0 ? maxArea : input.Width * (double)input.Height * 0.5;
                int count = 0;
                double areaMax = 0;
                double areaTotal = 0;
                foreach (Point[] contour in contours)
                {
                    double area = Cv2.ContourArea(contour);
                    if (area < Math.Max(1, minArea) || area > limit)
                    {
                        continue;
                    }

                    count++;
                    areaMax = Math.Max(areaMax, area);
                    areaTotal += area;

                    Cv2.DrawContours(canvas, new[] { contour }, -1, new Scalar(0, 190, 220), 2);
                    Rect box = Cv2.BoundingRect(contour);
                    Cv2.PutText(canvas, string.Format("B{0} {1:F0}", count, area),
                        new Point(box.X, Math.Max(14, box.Y - 4)),
                        HersheyFonts.HersheySimplex, 0.42, new Scalar(0, 120, 160), 1, LineTypes.AntiAlias);
                }

                double areaMean = count == 0 ? 0 : areaTotal / count;
                step.SetValue("blob.count", count);
                step.SetValue("blob.areaMax", areaMax);
                step.SetValue("blob.areaMean", areaMean);
                step.Message = count == 0
                    ? "斑点：未找到符合条件的斑点（请检查阈值 / 面积范围）"
                    : string.Format("斑点：{0} 个（面积 {1:F0}–{2:F0} px²，平均 {3:F0} px²）",
                        count, Math.Max(1, minArea), areaMax, areaMean);
                DrawBanner(canvas, "BLOB " + count, new Scalar(24, 126, 122));
            }

            return canvas;
        }

        /// <summary>
        /// 卡尺测距（CogCaliperTool）：在图像中线（水平或垂直）上逐像素求灰度梯度，
        /// 取首末两条边缘的距离作为测量宽度，并输出边缘数量与中点坐标。
        /// </summary>
        private Mat ExecuteCaliper(FlowNode node, Mat input, AlgorithmParameter p, FlowStepResult step)
        {
            bool horizontal = node.GetText(FlowParamKeys.ScanDirection) != "垂直";
            double edgeThreshold = Math.Max(1, node.GetNumber(FlowParamKeys.EdgeThreshold));
            double pixel = node.GetNumber(FlowParamKeys.PixelSize);
            if (pixel <= 0)
            {
                pixel = p == null ? 0.05 : p.PixelSizeMm;
            }

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            {
                int lines = horizontal ? gray.Rows : gray.Cols;
                int length = horizontal ? gray.Cols : gray.Rows;
                int lineIndex = lines / 2;

                List<int> edges = new List<int>();
                int previous = ReadPixel(gray, horizontal, lineIndex, 0);
                for (int i = 1; i < length; i++)
                {
                    int current = ReadPixel(gray, horizontal, lineIndex, i);
                    if (Math.Abs(current - previous) >= edgeThreshold)
                    {
                        edges.Add(i);
                    }

                    previous = current;
                }

                List<int> merged = MergeEdges(edges, 3);
                if (merged.Count < 2)
                {
                    step.Succeeded = false;
                    step.SetValue("caliper.count", merged.Count);
                    step.Message = string.Format("卡尺：只找到 {0} 条边缘（梯度阈值 {1:F0} 过高或扫描线没穿过目标）",
                        merged.Count, edgeThreshold);
                    DrawBanner(canvas, "CALIPER FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                int first = merged[0];
                int last = merged[merged.Count - 1];
                double widthPx = Math.Abs(last - first);
                double widthMm = widthPx * pixel;

                if (horizontal)
                {
                    Cv2.Line(canvas, new Point(0, lineIndex), new Point(canvas.Width - 1, lineIndex),
                        new Scalar(210, 210, 210), 1);
                    foreach (int x in merged)
                    {
                        Cv2.Circle(canvas, new Point(x, lineIndex), 4, new Scalar(0, 0, 255), -1);
                    }

                    Cv2.Line(canvas, new Point(first, lineIndex), new Point(last, lineIndex),
                        new Scalar(0, 215, 255), 2);
                }
                else
                {
                    Cv2.Line(canvas, new Point(lineIndex, 0), new Point(lineIndex, canvas.Height - 1),
                        new Scalar(210, 210, 210), 1);
                    foreach (int y in merged)
                    {
                        Cv2.Circle(canvas, new Point(lineIndex, y), 4, new Scalar(0, 0, 255), -1);
                    }

                    Cv2.Line(canvas, new Point(lineIndex, first), new Point(lineIndex, last),
                        new Scalar(0, 215, 255), 2);
                }

                double centerX = horizontal ? (first + last) / 2.0 : lineIndex;
                double centerY = horizontal ? lineIndex : (first + last) / 2.0;
                string label = string.Format("{0:F2} mm ({1:F0} px)", widthMm, widthPx);
                Cv2.PutText(canvas, label, new Point((int)Math.Max(4, centerX - 60), (int)Math.Max(16, centerY - 12)),
                    HersheyFonts.HersheySimplex, 0.55, new Scalar(0, 120, 240), 2, LineTypes.AntiAlias);

                step.SetValue("caliper.width", widthMm);
                step.SetValue("caliper.count", merged.Count);
                step.SetValue("caliper.centerX", centerX);
                step.SetValue("caliper.centerY", centerY);
                step.Message = string.Format("卡尺（{0}扫描）：{1} 条边缘，首末间距 {2:F2} mm（{3:F0} px × {4:F3} mm/px）",
                    horizontal ? "水平" : "垂直", merged.Count, widthMm, widthPx, pixel);
                DrawBanner(canvas, string.Format("CALIPER {0:F2}mm", widthMm), new Scalar(156, 92, 46));
            }

            return canvas;
        }

        /// <summary>
        /// 圆查找（CogFindCircleTool）：中值滤波后做霍夫圆检测，取票数最高的圆，
        /// 输出圆心与半径，并画出拟合圆（失败时节点判红，便于发现参数不合适）。
        /// </summary>
        private Mat ExecuteCircle(FlowNode node, Mat input, FlowStepResult step)
        {
            int minRadius = Math.Max(1, (int)node.GetNumber(FlowParamKeys.MinRadius));
            int maxRadius = (int)node.GetNumber(FlowParamKeys.MaxRadius);
            int accumulator = Clamp((int)node.GetNumber(FlowParamKeys.AccumulatorThreshold), 5, 200);
            if (maxRadius <= minRadius)
            {
                maxRadius = Math.Max(minRadius + 1, Math.Min(input.Width, input.Height) / 2);
            }

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat blurred = new Mat())
            {
                Cv2.MedianBlur(gray, blurred, 5);
                CircleSegment[] circles = Cv2.HoughCircles(blurred, HoughModes.Gradient, 1.2,
                    Math.Max(10, minRadius * 2), 100, accumulator, minRadius, maxRadius);

                if (circles == null || circles.Length == 0)
                {
                    step.Succeeded = false;
                    step.SetValue("circle.count", 0);
                    step.Message = string.Format("圆查找：未找到圆（半径 {0}–{1} px，累加器阈值 {2}；可调小阈值或放宽半径）",
                        minRadius, maxRadius, accumulator);
                    DrawBanner(canvas, "CIRCLE FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                CircleSegment best = circles[0];
                Point center = new Point((int)Math.Round(best.Center.X), (int)Math.Round(best.Center.Y));
                int radius = (int)Math.Round(best.Radius);
                Cv2.Circle(canvas, center, radius, new Scalar(255, 150, 30), 2);
                Cv2.DrawMarker(canvas, center, new Scalar(0, 0, 255), MarkerTypes.Cross, 18, 2);
                Cv2.PutText(canvas, string.Format("R {0} px", radius),
                    new Point(Math.Max(2, center.X - radius), Math.Max(16, center.Y - radius - 6)),
                    HersheyFonts.HersheySimplex, 0.5, new Scalar(0, 120, 200), 1, LineTypes.AntiAlias);

                step.SetValue("circle.count", circles.Length);
                step.SetValue("circle.radius", radius);
                step.SetValue("circle.centerX", best.Center.X);
                step.SetValue("circle.centerY", best.Center.Y);
                step.Message = string.Format("圆查找：{0} 个圆，最佳圆心 ({1:F1}, {2:F1}) px，半径 {3:F1} px",
                    circles.Length, best.Center.X, best.Center.Y, best.Radius);
                DrawBanner(canvas, string.Format("CIRCLE R{0}", radius), new Scalar(52, 100, 176));
            }

            return canvas;
        }

        /// <summary>
        /// 模板匹配（CogPMAlignTool 简化版）：用模板图在输入图上做归一化相关匹配，
        /// 可选 ±角度搜索；得分低于下限时节点判失败。模板为空时用图像中央区域自动取模板。
        /// </summary>
        private Mat ExecutePattern(FlowNode node, Mat input, FlowStepResult step)
        {
            string templateUrl = node.GetText(FlowParamKeys.TemplatePath);
            double threshold = node.GetNumber(FlowParamKeys.MatchThreshold);
            double angleRange = node.GetNumber(FlowParamKeys.AngleRange);
            double angleStep = Math.Max(1, node.GetNumber(FlowParamKeys.AngleStep));

            Mat canvas = input.Clone();
            using (Mat gray = ToGray(input))
            using (Mat template = new Mat())
            {
                bool fromFile = false;
                if (!string.IsNullOrWhiteSpace(templateUrl) && File.Exists(templateUrl))
                {
                    using (Mat raw = Cv2.ImRead(templateUrl, ImreadModes.Grayscale))
                    {
                        if (!raw.Empty())
                        {
                            raw.CopyTo(template);
                            fromFile = true;
                        }
                    }
                }

                if (template.Empty())
                {
                    int width = Math.Max(8, gray.Width * 3 / 10);
                    int height = Math.Max(8, gray.Height * 3 / 10);
                    Rect rect = new Rect((gray.Width - width) / 2, (gray.Height - height) / 2, width, height);
                    using (Mat crop = new Mat(gray, rect))
                    {
                        crop.CopyTo(template);
                    }
                }

                if (template.Width > gray.Width || template.Height > gray.Height)
                {
                    step.Succeeded = false;
                    step.Message = string.Format("模板匹配：模板 {0}×{1} 大于输入图 {2}×{3}，无法匹配",
                        template.Width, template.Height, gray.Width, gray.Height);
                    DrawBanner(canvas, "PATTERN FAILED", new Scalar(0, 0, 220));
                    return canvas;
                }

                double bestScore = -1;
                double bestAngle = 0;
                Point bestLocation = new Point(0, 0);

                for (double angle = -angleRange; angle <= angleRange + 1e-6; angle += angleStep)
                {
                    using (Mat rotated = RotateTemplate(template, angle))
                    using (Mat scores = new Mat())
                    {
                        Cv2.MatchTemplate(gray, rotated, scores, TemplateMatchModes.CCoeffNormed);

                        double minValue;
                        double maxValue;
                        Point minLocation;
                        Point maxLocation;
                        Cv2.MinMaxLoc(scores, out minValue, out maxValue, out minLocation, out maxLocation);

                        if (maxValue > bestScore)
                        {
                            bestScore = maxValue;
                            bestAngle = angle;
                            bestLocation = maxLocation;
                        }
                    }

                    if (angleRange <= 0)
                    {
                        break;
                    }
                }

                Rect box = new Rect(bestLocation.X, bestLocation.Y, template.Width, template.Height);
                bool pass = bestScore >= threshold;
                Scalar color = pass ? new Scalar(0, 180, 60) : new Scalar(0, 0, 255);
                Cv2.Rectangle(canvas, box, color, 2);
                Cv2.DrawMarker(canvas,
                    new Point(box.X + box.Width / 2, box.Y + box.Height / 2), color, MarkerTypes.Cross, 20, 2);
                Cv2.PutText(canvas, string.Format("S {0:F2} A {1:F1}", bestScore, bestAngle),
                    new Point(box.X, Math.Max(16, box.Y - 6)),
                    HersheyFonts.HersheySimplex, 0.5, color, 1, LineTypes.AntiAlias);

                step.SetValue("match.count", 1);
                step.SetValue("match.score", bestScore);
                step.SetValue("match.x", box.X + box.Width / 2.0);
                step.SetValue("match.y", box.Y + box.Height / 2.0);
                step.SetValue("match.angle", bestAngle);
                step.Succeeded = pass;
                step.Message = string.Format("模板匹配：得分 {0:F3}（下限 {1:F3}），位置 ({2}, {3})，角度 {4:F1}°，模板{5}",
                    bestScore, threshold, box.X + box.Width / 2, box.Y + box.Height / 2, bestAngle,
                    fromFile ? " " + Path.GetFileName(templateUrl) : "取自图像中央区域");
                DrawBanner(canvas, string.Format("{0} SCORE {1:F2}", pass ? "MATCH" : "MISMATCH", bestScore), color);
            }

            return canvas;
        }

        private static int ReadPixel(Mat gray, bool horizontal, int lineIndex, int offset)
        {
            return horizontal ? gray.At<byte>(lineIndex, offset) : gray.At<byte>(offset, lineIndex);
        }

        /// <summary>把相邻（间隔 ≤ gap）的梯度点合并成一条边缘，返回每条边缘的代表位置。</summary>
        private static List<int> MergeEdges(List<int> edges, int gap)
        {
            List<int> merged = new List<int>();
            if (edges == null || edges.Count == 0)
            {
                return merged;
            }

            int groupStart = edges[0];
            int groupEnd = edges[0];
            for (int i = 1; i < edges.Count; i++)
            {
                if (edges[i] - groupEnd <= gap)
                {
                    groupEnd = edges[i];
                    continue;
                }

                merged.Add((groupStart + groupEnd) / 2);
                groupStart = edges[i];
                groupEnd = edges[i];
            }

            merged.Add((groupStart + groupEnd) / 2);
            return merged;
        }

        private static Mat RotateTemplate(Mat template, double angle)
        {
            if (Math.Abs(angle) < 1e-6)
            {
                return template.Clone();
            }

            Mat rotated = new Mat();
            Point2f center = new Point2f(template.Cols / 2f, template.Rows / 2f);
            using (Mat map = Cv2.GetRotationMatrix2D(center, angle, 1.0))
            {
                Cv2.WarpAffine(template, rotated, map, template.Size(), InterpolationFlags.Linear,
                    BorderTypes.Replicate);
            }

            return rotated;
        }

        /// <summary>在图像右上角画一个迷你直方图（仅在 3 通道画布上画，避免通道不匹配）。</summary>
        private static void DrawHistogramOverlay(Mat canvas, Mat hist, int bins)
        {
            int width = Math.Min(160, Math.Max(60, canvas.Width / 5));
            int height = Math.Min(90, Math.Max(40, canvas.Height / 6));
            Rect area = new Rect(Math.Max(6, canvas.Width - width - 8), 8, width, height);

            using (Mat overlay = new Mat(height, width, MatType.CV_8UC3, new Scalar(20, 20, 20)))
            {
                for (int i = 0; i < bins; i++)
                {
                    float value = hist.At<float>(i, 0);
                    int barHeight = (int)Math.Round(value * (height - 4));
                    if (barHeight <= 0)
                    {
                        continue;
                    }

                    int x = i * width / bins;
                    int barWidth = Math.Max(1, width / bins - 1);
                    Cv2.Rectangle(overlay,
                        new Point(x, height - 2 - barHeight),
                        new Point(Math.Min(width - 1, x + barWidth), height - 2),
                        new Scalar(120, 200, 240), -1);
                }

                using (Mat roi = new Mat(canvas, area))
                {
                    Cv2.AddWeighted(overlay, 0.85, roi, 0.15, 0, roi);
                }
            }

            Cv2.Rectangle(canvas, area, new Scalar(150, 150, 150), 1);
        }

        #endregion

        /// <summary>
        /// 结果判定节点：从 Job 汇总值里取判定指标，按节点规则判 PASS / FAIL。
        /// 对应 VisionPro 的 Result 工具：输入端子接上游的数值输出，输出 PASS/FAIL 给 Job。
        /// </summary>
        private Mat ExecuteResult(FlowNode node, Mat input, FlowStepResult step, IDictionary<string, double> jobValues)
        {
            JobRule rule = node.GetRule() ?? new JobRule();
            JobMetricSpec metric = JobMetricCatalog.Get(rule.MetricKey);
            Mat canvas = input.Clone();

            double value = 0;
            bool found = jobValues != null && jobValues.TryGetValue(rule.MetricKey, out value);
            if (!found)
            {
                step.Succeeded = false;
                step.Message = string.Format("判定 FAIL：上游没有输出指标“{0}”，请先接入对应工具（如宽度需要尺寸测量）。",
                    metric.Label);
                step.SetValue("result.value", 0);
                step.SetValue("result.threshold", rule.Threshold);
                DrawBanner(canvas, "RESULT FAIL NO-VALUE", new Scalar(0, 0, 220));
                return canvas;
            }

            bool pass = rule.Evaluate(value);
            step.Succeeded = pass;
            step.SetValue("result.value", value);
            step.SetValue("result.threshold", rule.Threshold);
            step.SetValue("result.verdict", pass ? 1 : 0);

            string unit = string.IsNullOrWhiteSpace(metric.Unit) ? string.Empty : metric.Unit;
            step.Message = string.Format("判定 {0}：{1} = {2:F3} {3}（规则 {4} {5:F3}）",
                pass ? "PASS" : "FAIL", metric.Label, value, unit,
                JobRuleText.ToText(rule.Operator), rule.Threshold);

            string asciiKey = rule.MetricKey.Replace('.', '_').ToUpperInvariant();
            DrawBanner(canvas, string.Format("{0} {1} {2:F2}", pass ? "PASS" : "FAIL", asciiKey, value),
                pass ? new Scalar(0, 140, 0) : new Scalar(0, 0, 220));
            return canvas;
        }

        #endregion

        #region 图像工具

        private static Mat ToBgr(Mat raw)
        {
            if (raw.Channels() == 1)
            {
                Mat bgr = new Mat();
                Cv2.CvtColor(raw, bgr, ColorConversionCodes.GRAY2BGR);
                return bgr;
            }

            if (raw.Channels() == 4)
            {
                Mat bgr = new Mat();
                Cv2.CvtColor(raw, bgr, ColorConversionCodes.BGRA2BGR);
                return bgr;
            }

            return raw.Channels() == 3 ? raw.Clone() : new Mat();
        }

        private static Mat ToGray(Mat input)
        {
            if (input.Channels() == 1)
            {
                return input.Clone();
            }

            Mat gray = new Mat();
            Cv2.CvtColor(input, gray, ColorConversionCodes.BGR2GRAY);
            return gray;
        }

        /// <summary>按工程参数做滤波 + 二值化，作为各节点的公共预处理。</summary>
        private static Mat BuildBinary(Mat gray, AlgorithmParameter p)
        {
            int kernel = MakeOdd(p.BlurKernel);
            Mat blur = new Mat();
            if (kernel > 1)
            {
                Cv2.GaussianBlur(gray, blur, new Size(kernel, kernel), 0);
            }
            else
            {
                gray.CopyTo(blur);
            }

            Mat binary = new Mat();
            if (p.UseAdaptiveThreshold)
            {
                Cv2.AdaptiveThreshold(blur, binary, 255, AdaptiveThresholdTypes.GaussianC, ThresholdTypes.Binary, Math.Max(3, kernel), 5);
            }
            else
            {
                Cv2.Threshold(blur, binary, Clamp(p.Threshold, 0, 255), 255,
                    p.InvertBinary ? ThresholdTypes.BinaryInv : ThresholdTypes.Binary);
            }

            blur.Dispose();
            return binary;
        }

        /// <summary>按节点参数（阈值 / 反相 / 滤波核）二值化。</summary>
        private static Mat BuildBinary(Mat gray, int threshold, bool invert, int blurKernel)
        {
            int kernel = MakeOdd(Math.Max(1, blurKernel));
            Mat blur = new Mat();
            if (kernel > 1)
            {
                Cv2.GaussianBlur(gray, blur, new Size(kernel, kernel), 0);
            }
            else
            {
                gray.CopyTo(blur);
            }

            Mat binary = new Mat();
            Cv2.Threshold(blur, binary, Clamp(threshold, 0, 255), 255,
                invert ? ThresholdTypes.BinaryInv : ThresholdTypes.Binary);
            blur.Dispose();
            return binary;
        }

        private static Point[] FindLargestContour(Mat binary, AlgorithmParameter p)
        {
            return FindLargestContour(binary, p.MinContourArea);
        }

        private static Point[] FindLargestContour(Mat binary, double minArea)
        {
            Point[][] contours;
            HierarchyIndex[] hierarchy;
            Cv2.FindContours(binary, out contours, out hierarchy, RetrievalModes.External, ContourApproximationModes.ApproxSimple);

            Point[] largest = null;
            double largestArea = 0;
            foreach (Point[] contour in contours)
            {
                double area = Cv2.ContourArea(contour);
                if (area < Math.Max(0, minArea))
                {
                    continue;
                }

                if (area > largestArea)
                {
                    largestArea = area;
                    largest = contour;
                }
            }

            return largest;
        }

        /// <summary>在图像左下角绘制半透明结果条（只支持 ASCII 文本）。</summary>
        private static void DrawBanner(Mat canvas, string text, Scalar color)
        {
            int baseline;
            Size textSize = Cv2.GetTextSize(text, HersheyFonts.HersheySimplex, 0.6, 1, out baseline);
            int width = Math.Min(textSize.Width + 16, canvas.Width - 12);
            Rect box = new Rect(6, Math.Max(4, canvas.Height - textSize.Height - 16), Math.Max(40, width), textSize.Height + 10);

            using (Mat overlay = canvas.Clone())
            {
                Cv2.Rectangle(overlay, box, color, -1);
                Cv2.AddWeighted(overlay, 0.72, canvas, 0.28, 0, canvas);
            }

            Cv2.Rectangle(canvas, box, color, 1);
            Cv2.PutText(canvas, text, new Point(box.X + 8, box.Y + box.Height - 6),
                HersheyFonts.HersheySimplex, 0.6, new Scalar(255, 255, 255), 1, LineTypes.AntiAlias);
        }

        private static Rect ResolveRoi(RoiRegion roi, int width, int height)
        {
            if (roi == null || roi.Width <= 0 || roi.Height <= 0)
            {
                return new Rect(0, 0, width, height);
            }

            int x = Clamp(roi.X, 0, Math.Max(0, width - 1));
            int y = Clamp(roi.Y, 0, Math.Max(0, height - 1));
            int w = Math.Min(roi.Width, width - x);
            int h = Math.Min(roi.Height, height - y);
            if (w <= 1 || h <= 1)
            {
                return new Rect(0, 0, width, height);
            }

            return new Rect(x, y, w, h);
        }

        private static int MakeOdd(int value)
        {
            int v = Math.Max(1, value);
            return v % 2 == 0 ? v + 1 : v;
        }

        private static int Clamp(int value, int min, int max)
        {
            return value < min ? min : (value > max ? max : value);
        }

        private static double NormalizeAngle(float angle)
        {
            double a = angle;
            while (a < 0)
            {
                a += 90;
            }

            while (a >= 90)
            {
                a -= 90;
            }

            return Math.Round(a, 1);
        }

        private static Bitmap MatToBitmap(Mat mat)
        {
            byte[] buffer;
            Cv2.ImEncode(".png", mat, out buffer);
            using (MemoryStream stream = new MemoryStream(buffer))
            using (Bitmap temp = new Bitmap(stream))
            {
                return new Bitmap(temp);
            }
        }

        #endregion
    }
}

