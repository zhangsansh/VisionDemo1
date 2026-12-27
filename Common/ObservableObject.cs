using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace VisionDemo1.Common
{
    /// <summary>
    /// MVVM 基础类：属性变更通知。所有 ViewModel 均继承本类，
    /// 视图层只需响应 PropertyChanged 即可完成刷新，避免视图直接操作业务对象。
    /// </summary>
    public abstract class ObservableObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChangedEventHandler handler = PropertyChanged;
            if (handler != null)
            {
                handler(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        protected void OnPropertyChanged(params string[] propertyNames)
        {
            if (propertyNames == null)
            {
                return;
            }

            foreach (string name in propertyNames)
            {
                OnPropertyChanged(name);
            }
        }

        /// <summary>赋值并在值变化时触发通知，返回是否真的变化。</summary>
        protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = null)
        {
            if (EqualityComparer<T>.Default.Equals(field, value))
            {
                return false;
            }

            field = value;
            OnPropertyChanged(propertyName);
            return true;
        }
    }
}
