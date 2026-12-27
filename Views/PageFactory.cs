using System.Windows.Forms;
using VisionDemo1.Common;
using VisionDemo1.Views.Pages;

namespace VisionDemo1.Views
{
    /// <summary>
    /// 页面工厂：按页面 Key 创建对应 UserControl（延迟创建，首次访问才实例化）。
    /// 新增二级页面只需在此登记 + 在 PageRegistry 增加节点。
    /// </summary>
    public static class PageFactory
    {
        public static UserControl Create(string pageKey)
        {
            switch (pageKey)
            {
                case PageKeys.ProjectList:
                    return new ProjectListUC();
                case PageKeys.ProjectProperty:
                    return new ProjectPropertyUC();
                case PageKeys.ImageAnalysis:
                    return new ImageAnalysisUC();
                case PageKeys.Workbench:
                    return new VisionWorkbenchUC();
                case PageKeys.Wizard:
                    return new ApplicationWizardUC();
                case PageKeys.FlowDesign:
                    return new FlowDesignUC();
                case PageKeys.Charts:
                    return new ChartsUC();
                case PageKeys.Records:
                    return new RecordListUC();
                case PageKeys.Logs:
                    return new LogUC();
                case PageKeys.AlgorithmSetting:
                    return new AlgorithmSettingUC();
                default:
                    return null;
            }
        }
    }
}
