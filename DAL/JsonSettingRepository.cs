using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using VisionDemo1.Common;
using VisionDemo1.Models;

namespace VisionDemo1.DAL
{
    /// <summary>应用设置的 JSON 仓储。</summary>
    public class JsonSettingRepository : ISettingRepository
    {
        private readonly string _settingFile;

        public JsonSettingRepository()
            : this(AppPaths.SettingFile)
        {
        }

        public JsonSettingRepository(string settingFile)
        {
            _settingFile = settingFile;
        }

        public AppSetting Load()
        {
            try
            {
                if (!File.Exists(_settingFile))
                {
                    return new AppSetting();
                }

                string content = File.ReadAllText(_settingFile, Encoding.UTF8);
                AppSetting setting = JsonConvert.DeserializeObject<AppSetting>(content, JsonProjectRepository.SerializerSettings);
                if (setting == null)
                {
                    return new AppSetting();
                }

                if (setting.RecentProjects == null)
                {
                    setting.RecentProjects = new List<string>();
                }

                return setting;
            }
            catch (Exception)
            {
                // 配置文件损坏时回退到默认值，保证程序可用
                return new AppSetting();
            }
        }

        public void Save(AppSetting setting)
        {
            if (setting == null)
            {
                throw new ArgumentNullException("setting");
            }

            string directory = Path.GetDirectoryName(_settingFile);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(_settingFile, JsonConvert.SerializeObject(setting, JsonProjectRepository.SerializerSettings), new UTF8Encoding(true));
        }

        public void AddRecentProject(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            AppSetting setting = Load();
            setting.RecentProjects.RemoveAll(p => string.Equals(p, filePath, StringComparison.OrdinalIgnoreCase));
            setting.RecentProjects.Insert(0, filePath);
            while (setting.RecentProjects.Count > 10)
            {
                setting.RecentProjects.RemoveAt(setting.RecentProjects.Count - 1);
            }

            setting.LastProjectPath = filePath;
            Save(setting);
        }
    }
}
