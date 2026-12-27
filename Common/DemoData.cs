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
    }
}
