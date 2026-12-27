using System;
using System.Collections.Generic;
using System.IO;
using VisionDemo1.Common;
using VisionDemo1.DAL;
using VisionDemo1.Models;

namespace VisionDemo1.BLL
{
    /// <summary>业务逻辑层（BLL）契约：工程生命周期管理。</summary>
    public interface IProjectService
    {
        VisionProject CreateNew(string name, string code);

        VisionProject Load(string filePath);

        void Save(VisionProject project, string filePath);

        string GetDefaultProjectPath(VisionProject project);

        IList<ProjectListItem> GetProjectList(int maxCount = 30);

        void MarkRecent(string filePath);

        AppSetting GetSetting();

        void SaveSetting(AppSetting setting);
    }

    /// <summary>
    /// 工程业务：新建 / 打开（导入）/ 保存 / 工程列表。
    /// 只做业务流程与校验，文件读写在 DAL 完成。
    /// </summary>
    public class ProjectService : IProjectService
    {
        private readonly IProjectRepository _projectRepository;
        private readonly ISettingRepository _settingRepository;

        public ProjectService(IProjectRepository projectRepository, ISettingRepository settingRepository)
        {
            if (projectRepository == null)
            {
                throw new ArgumentNullException("projectRepository");
            }

            if (settingRepository == null)
            {
                throw new ArgumentNullException("settingRepository");
            }

            _projectRepository = projectRepository;
            _settingRepository = settingRepository;
        }

        public VisionProject CreateNew(string name, string code)
        {
            string projectName = string.IsNullOrWhiteSpace(name) ? "新建工程_" + DateTime.Now.ToString("yyyyMMdd_HHmm") : name.Trim();

            VisionProject project = new VisionProject
            {
                Name = projectName,
                Code = string.IsNullOrWhiteSpace(code) ? "WELD-VISION-01" : code.Trim(),
                Remark = "演示工程：加载图像后点击“执行分析”即可得到指标与图表。"
            };

            // 预置一个覆盖主体的 ROI，让新工程打开即可看到多级页面效果
            project.Rois.Add(new RoiRegion
            {
                Name = "ROI-1 主体区域",
                X = 80,
                Y = 60,
                Width = 640,
                Height = 470,
                Enabled = true
            });

            return project;
        }

        public VisionProject Load(string filePath)
        {
            VisionProject project = _projectRepository.Load(filePath);
            return project;
        }

        public void Save(VisionProject project, string filePath)
        {
            if (project == null)
            {
                throw new ArgumentNullException("project");
            }

            if (string.IsNullOrWhiteSpace(project.Name))
            {
                throw new InvalidOperationException("工程名称不能为空，请先在“工程属性”页填写。");
            }

            if (string.IsNullOrWhiteSpace(filePath))
            {
                throw new ArgumentException("未指定工程保存路径。", "filePath");
            }

            if (!string.Equals(Path.GetExtension(filePath), AppPaths.ProjectExtension, StringComparison.OrdinalIgnoreCase))
            {
                filePath = filePath + AppPaths.ProjectExtension;
            }

            _projectRepository.Save(project, filePath);
            _settingRepository.AddRecentProject(filePath);
        }

        public string GetDefaultProjectPath(VisionProject project)
        {
            string name = AppPaths.ToSafeFileName(project == null ? null : project.Name);
            return Path.Combine(AppPaths.DefaultProjectDirectory, name + AppPaths.ProjectExtension);
        }

        public IList<ProjectListItem> GetProjectList(int maxCount = 30)
        {
            List<ProjectListItem> list = new List<ProjectListItem>();
            HashSet<string> visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // 1) 最近打开的工程优先
            AppSetting setting = _settingRepository.Load();
            foreach (string path in setting.RecentProjects)
            {
                if (list.Count >= maxCount)
                {
                    break;
                }

                AddItem(list, visited, path);
            }

            // 2) 再补充默认工程目录下的全部工程
            foreach (string path in _projectRepository.ListProjectFiles(AppPaths.DefaultProjectDirectory))
            {
                if (list.Count >= maxCount)
                {
                    break;
                }

                AddItem(list, visited, path);
            }

            return list;
        }

        private void AddItem(List<ProjectListItem> list, HashSet<string> visited, string path)
        {
            if (string.IsNullOrWhiteSpace(path) || visited.Contains(path))
            {
                return;
            }

            visited.Add(path);
            bool exists = File.Exists(path);
            ProjectListItem item = new ProjectListItem
            {
                FilePath = path,
                Name = Path.GetFileNameWithoutExtension(path),
                Code = "-",
                ModifyTime = DateTime.MinValue,
                Exists = exists
            };

            if (exists)
            {
                try
                {
                    VisionProject project = _projectRepository.Load(path);
                    item.Name = project.Name;
                    item.Code = project.Code;
                    item.ModifyTime = project.ModifyTime;
                }
                catch (Exception ex)
                {
                    item.Code = "无法读取";
                    AppServices.Log.Warn(string.Format("读取工程信息失败：{0}，{1}", path, ex.Message));
                }
            }
            else
            {
                item.Code = "文件不存在";
            }

            list.Add(item);
        }

        public void MarkRecent(string filePath)
        {
            _settingRepository.AddRecentProject(filePath);
        }

        public AppSetting GetSetting()
        {
            return _settingRepository.Load();
        }

        public void SaveSetting(AppSetting setting)
        {
            _settingRepository.Save(setting);
        }
    }
}
