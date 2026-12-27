using System;

namespace VisionDemo1.Common
{
    /// <summary>页面导航契约：多级页面之间只通过导航服务跳转，不直接引用视图类型。</summary>
    public interface INavigationService
    {
        event Action<string> NavigateRequested;

        void Navigate(string pageKey);

        string CurrentPageKey { get; }
    }

    /// <summary>导航服务实现，由 MainForm 订阅并真正切换页面。</summary>
    public class NavigationService : INavigationService
    {
        public event Action<string> NavigateRequested;

        public string CurrentPageKey { get; private set; }

        public void Navigate(string pageKey)
        {
            if (string.IsNullOrWhiteSpace(pageKey))
            {
                return;
            }

            CurrentPageKey = pageKey;
            Action<string> handler = NavigateRequested;
            if (handler != null)
            {
                handler(pageKey);
            }
        }
    }
}
