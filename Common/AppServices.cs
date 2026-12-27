using VisionDemo1.BLL;
using VisionDemo1.DAL;

namespace VisionDemo1.Common
{
    /// <summary>
    /// 组合根 / 服务定位器：集中装配三层对象，视图与 ViewModel 只取接口。
    /// 依赖方向固定为：视图层 -> BLL -> DAL -> Models，Models 不依赖任何层。
    /// </summary>
    public static class AppServices
    {
        public static ILogService Log { get; private set; }

        public static IProjectRepository ProjectRepository { get; private set; }

        public static ISettingRepository SettingRepository { get; private set; }

        public static IRecordRepository RecordRepository { get; private set; }

        public static IProjectService ProjectService { get; private set; }

        public static IVisionAnalysisService VisionService { get; private set; }

        public static IVisionFlowService FlowService { get; private set; }

        public static IRecordService RecordService { get; private set; }

        /// <summary>Job 业务：报告 / 统计 / 运行日志（QuickBuild 的 Job 层）。</summary>
        public static IJobService JobService { get; private set; }

        public static IDialogService DialogService { get; set; }

        public static INavigationService Navigation { get; private set; }

        public static VisionSession Session { get; private set; }

        public static bool IsInitialized { get; private set; }

        public static void Initialize()
        {
            if (IsInitialized)
            {
                return;
            }

            AppPaths.EnsureAll();

            Log = new LogService(AppPaths.LogDirectory);
            ProjectRepository = new JsonProjectRepository();
            SettingRepository = new JsonSettingRepository();
            RecordRepository = new JsonRecordRepository();

            ProjectService = new ProjectService(ProjectRepository, SettingRepository);
            VisionService = new VisionAnalysisService();
            FlowService = new VisionFlowService();
            RecordService = new RecordService(RecordRepository);
            JobService = new JobService(Log);

            Navigation = new NavigationService();
            Session = new VisionSession();

            IsInitialized = true;
            Log.Info("系统初始化完成，数据目录：" + AppPaths.DataDirectory);

            try
            {
                DemoData.EnsureDemoProject();
            }
            catch (System.Exception ex)
            {
                Log.Error("生成演示工程失败", ex);
            }
        }
    }
}
