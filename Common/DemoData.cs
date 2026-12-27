using System;
using System.IO;
using VisionDemo1.BLL;
using VisionDemo1.Models;

namespace VisionDemo1.Common
{
    /// <summary>
    /// 演示数据：首次运行且工程目录为空时，自动生成“演示工程 + 示例图像”，
    /// 让程序打开即可完整走通 工程 → 分析 → 图表 → 记录 的流程。
    /// </summary>
    public static class DemoData
    {
        public static void EnsureDemoProject()
        {
            if (!Directory.Exists(AppPaths.DefaultProjectDirectory))
            {
                Directory.CreateDirectory(AppPaths.DefaultProjectDirectory);
            }

            string[] exists = Directory.GetFiles(AppPaths.DefaultProjectDirectory, "*" + AppPaths.ProjectExtension);
            if (exists.Length > 0)
            {
                UpgradeDemoFlow(exists);
                return;
            }

            string imagePath = Path.Combine(AppPaths.DataDirectory, "demo_sample.png");
            if (!File.Exists(imagePath))
            {
                SelfTest.CreateTestImage(imagePath);
            }

            VisionProject project = AppServices.ProjectService.CreateNew("演示工程-圆孔检测", "DEMO-VISION-01");
            project.ImagePath = imagePath;
            project.Remark = "首次运行自动生成的演示工程：可直接点击“加载图像 → 执行分析”体验完整流程。";
            project.Parameter.PixelSizeMm = 0.05;

            string file = Path.Combine(AppPaths.DefaultProjectDirectory, "演示工程-圆孔检测" + AppPaths.ProjectExtension);
            AppServices.ProjectService.Save(project, file);
            AppServices.Log.Info("已生成演示工程：" + file);
        }

        /// <summary>
        /// 旧版演示工程的流程是 6 个节点（没有“结果判定”），新版 Job 需要一个判定节点。
        /// 只升级演示工程本身（自动生成的资产，不含用户自建工程）：在链尾补一个结果判定节点，
        /// 默认规则“宽度 ≥ 1 mm”，让打开程序就能在 Job 状态栏看到 PASS/FAIL。
        /// </summary>
        private static void UpgradeDemoFlow(string[] projectFiles)
        {
            foreach (string file in projectFiles)
            {
                if (!string.Equals(Path.GetFileName(file), "演示工程-圆孔检测" + AppPaths.ProjectExtension,
                    StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                try
                {
                    VisionProject project = AppServices.ProjectService.Load(file);
                    if (project.Flow == null || project.Flow.Nodes == null || project.Flow.Nodes.Count == 0)
                    {
                        return;
                    }

                    if (project.Flow.Nodes.Exists(n => n.Type == FlowNodeType.Result))
                    {
                        return;
                    }

                    FlowNode tail = project.Flow.GetChain().Count > 0
                        ? project.Flow.GetChain()[project.Flow.GetChain().Count - 1]
                        : project.Flow.Nodes[project.Flow.Nodes.Count - 1];

                    FlowNode result = project.Flow.AddNode(FlowNodeType.Result, tail.X, tail.Y + 92);
                    result.SetText(FlowParamKeys.RuleMetric, JobMetricCatalog.LabelFromKey("dimension.width"));
                    result.SetText(FlowParamKeys.RuleOperator, JobRuleText.ToText(JobRuleOperator.GreaterOrEqual));
                    result.SetNumber(FlowParamKeys.RuleThreshold, 1);

                    string reason;
                    project.Flow.Connect(tail.Id, result.Id, out reason);
                    project.Flow.NormalizeGroups();

                    AppServices.ProjectService.Save(project, file);
                    AppServices.Log.Info("已升级演示工程流程（补结果判定节点）：" + file);
                }
                catch (Exception ex)
                {
                    // 升级失败不能影响启动：记录后继续
                    AppServices.Log.Error("升级演示工程流程失败：" + file, ex);
                }
            }
        }
    }
}
