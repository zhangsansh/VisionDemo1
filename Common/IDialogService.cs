namespace VisionDemo1.Common
{
    /// <summary>
    /// 对话框服务契约。ViewModel 不允许直接引用 WinForms 对话框，
    /// 统一通过该接口实现，保证 MVVM 分层与可测试性。
    /// </summary>
    public interface IDialogService
    {
        string OpenFile(string title, string filter, string initialDirectory);

        string SaveFile(string title, string filter, string fileName, string initialDirectory);

        void ShowInfo(string message);

        void ShowWarning(string message);

        void ShowError(string message);

        bool Confirm(string message);
    }
}
