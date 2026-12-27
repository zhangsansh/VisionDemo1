using System.Collections.Generic;

namespace VisionDemo1.Common
{
    /// <summary>多级页面的唯一标识。</summary>
    public static class PageKeys
    {
        public const string ProjectList = "project.list";
        public const string ProjectProperty = "project.property";
        public const string Workbench = "vision.workbench";
        public const string ImageAnalysis = "vision.analysis";
        public const string FlowDesign = "vision.flow";
        public const string Charts = "vision.charts";
        public const string Records = "data.records";
        public const string Logs = "data.logs";
        public const string AlgorithmSetting = "setting.algorithm";

        /// <summary>应用向导（Application Wizard）：分步生成一个可运行的视觉应用 / Job。</summary>
        public const string Wizard = "app.wizard";
    }

    /// <summary>导航树节点定义。</summary>
    public class PageNode
    {
        public PageNode(string key, string text, string hint)
        {
            Key = key;
            Text = text;
            Hint = hint;
            Children = new List<PageNode>();
        }

        public string Key { get; private set; }

        public string Text { get; private set; }

        /// <summary>页面用途说明，显示在页面头部。</summary>
        public string Hint { get; private set; }

        public List<PageNode> Children { get; private set; }
    }

    /// <summary>
    /// 页面注册表：统一维护“一级菜单 → 二级页面”的结构，
    /// MainForm 与 PageFactory 都从这里取配置，新增页面只需改这一处。
    /// </summary>
    public static class PageRegistry
    {
        public static List<PageNode> Build()
        {
            List<PageNode> roots = new List<PageNode>();

            PageNode project = new PageNode("menu.project", "工程管理", "工程的新建、打开、导入与参数维护");
            project.Children.Add(new PageNode(PageKeys.ProjectList, "工程列表", "浏览最近工程，双击即可打开或导入"));
            project.Children.Add(new PageNode(PageKeys.ProjectProperty, "工程属性", "维护工程名称、编码、图像路径与 ROI 区域"));
            roots.Add(project);

            PageNode vision = new PageNode("menu.vision", "视觉工作台", "工具箱 + 流程画布 + 图像显示的一体化工作区");
            vision.Children.Add(new PageNode(PageKeys.Workbench, "视觉工作台",
                "左：视觉工具箱 / 工具属性　中：流程画布（拖拽连线）　右：图像显示（右键菜单）"));
            vision.Children.Add(new PageNode(PageKeys.ImageAnalysis, "图像处理与测量", "预处理 / 二值化 / 边缘 / 轮廓尺寸测量"));
            vision.Children.Add(new PageNode(PageKeys.Charts, "分析图表", "灰度直方图、灰度投影曲线与评分趋势"));
            vision.Children.Add(new PageNode(PageKeys.Wizard, "应用向导",
                "分步生成视觉应用：图像源 → 工具与区域 → 参数 → 判定规则 → 输出 → 完成"));
            roots.Add(vision);

            PageNode data = new PageNode("menu.data", "数据管理", "检测记录与运行日志");
            data.Children.Add(new PageNode(PageKeys.Records, "检测记录", "按时间查询、统计与导出 CSV"));
            data.Children.Add(new PageNode(PageKeys.Logs, "运行日志", "查看程序运行与异常日志"));
            roots.Add(data);

            PageNode setting = new PageNode("menu.setting", "系统设置", "算法参数与运行配置");
            setting.Children.Add(new PageNode(PageKeys.AlgorithmSetting, "算法参数", "阈值、滤波、边缘与标定参数"));
            roots.Add(setting);

            return roots;
        }

        public static PageNode Find(string key, List<PageNode> nodes)
        {
            List<PageNode> list = nodes == null ? Build() : nodes;
            foreach (PageNode node in list)
            {
                if (node.Key == key)
                {
                    return node;
                }

                PageNode child = node.Children.Count > 0 ? Find(key, node.Children) : null;
                if (child != null)
                {
                    return child;
                }
            }

            return null;
        }
    }
}
