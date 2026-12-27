using System.Collections.Generic;

namespace VisionDemo1.Models
{
    /// <summary>
    /// 应用程序级设置（与工程无关），持久化在 Data\app.setting.json。
    /// </summary>
    public class AppSetting
    {
        public AppSetting()
        {
            RecentProjects = new List<string>();
            OperatorName = "操作员";
            AutoSaveRecord = true;
        }

        /// <summary>最近打开的工程文件路径（最多 10 条）。</summary>
        public List<string> RecentProjects { get; set; }

        /// <summary>上次打开的工程。</summary>
        public string LastProjectPath { get; set; }

        /// <summary>当前操作员，记录到检测记录中。</summary>
        public string OperatorName { get; set; }

        /// <summary>分析完成后是否自动写入检测记录。</summary>
        public bool AutoSaveRecord { get; set; }

        /// <summary>主窗体是否记住上次尺寸。</summary>
        public bool RememberWindowSize { get; set; }

        public int WindowWidth { get; set; }

        public int WindowHeight { get; set; }
    }
}
