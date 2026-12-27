using System.Collections.Generic;
using VisionDemo1.Models;

namespace VisionDemo1.DAL
{
    /// <summary>
    /// 数据访问层（DAL）契约：工程文件的读写。实现类不包含任何业务规则。
    /// </summary>
    public interface IProjectRepository
    {
        VisionProject Load(string filePath);

        void Save(VisionProject project, string filePath);

        bool Exists(string filePath);

        IEnumerable<string> ListProjectFiles(string directory);
    }

    /// <summary>数据访问层契约：应用设置（最近工程、操作员等）。</summary>
    public interface ISettingRepository
    {
        AppSetting Load();

        void Save(AppSetting setting);

        void AddRecentProject(string filePath);
    }

    /// <summary>数据访问层契约：检测记录。</summary>
    public interface IRecordRepository
    {
        IList<AnalysisRecord> Load(string projectId);

        void Append(AnalysisRecord record);

        void SaveAll(string projectId, IEnumerable<AnalysisRecord> records);

        void Clear(string projectId);

        string GetStorePath(string projectId);
    }
}
