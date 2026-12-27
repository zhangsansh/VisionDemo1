using System;
using System.IO;

namespace VisionDemo1.Common
{
    /// <summary>
    /// 统一的数据存放位置。所有持久化数据都放在程序目录 Data 下，
    /// 便于工程打包/迁移，也避免写入系统受保护目录导致权限问题。
    /// </summary>
    public static class AppPaths
    {
        public static string BaseDirectory
        {
            get { return AppDomain.CurrentDomain.BaseDirectory; }
        }

        public static string DataDirectory
        {
            get { return Path.Combine(BaseDirectory, "Data"); }
        }

        public static string LogDirectory
        {
            get { return Path.Combine(DataDirectory, "Logs"); }
        }

        public static string RecordDirectory
        {
            get { return Path.Combine(DataDirectory, "Records"); }
        }

        public static string DefaultProjectDirectory
        {
            get { return Path.Combine(DataDirectory, "Projects"); }
        }

        public static string SettingFile
        {
            get { return Path.Combine(DataDirectory, "app.setting.json"); }
        }

        public static string ProjectExtension
        {
            get { return ".vprj"; }
        }

        public static string ProjectFilter
        {
            get { return "视觉工程文件 (*.vprj)|*.vprj|所有文件 (*.*)|*.*"; }
        }

        public static string ImageFilter
        {
            get { return "图像文件 (*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff)|*.bmp;*.png;*.jpg;*.jpeg;*.tif;*.tiff|所有文件 (*.*)|*.*"; }
        }

        /// <summary>确保数据目录存在，任何持久化操作前调用。</summary>
        public static void EnsureAll()
        {
            Directory.CreateDirectory(DataDirectory);
            Directory.CreateDirectory(LogDirectory);
            Directory.CreateDirectory(RecordDirectory);
            Directory.CreateDirectory(DefaultProjectDirectory);
        }

        /// <summary>把业务 ID 转成合法文件名。</summary>
        public static string ToSafeFileName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                return "unknown";
            }

            foreach (char c in Path.GetInvalidFileNameChars())
            {
                name = name.Replace(c, '_');
            }

            return name.Trim();
        }
    }
}
