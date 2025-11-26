using ReactiveUI;

namespace XmindToExcelTool.ViewModels
{
    /// <summary>
    /// 字段视图模型，用于表示UI中的一个字段
    /// </summary>
    public class FieldViewModel : ReactiveObject
    {
        private string _value;

        /// <summary>
        /// 字段标题
        /// </summary>
        public string Title { get; }

        /// <summary>
        /// 字段键名
        /// </summary>
        public string Key { get; }

        /// <summary>
        /// 字段值
        /// </summary>
        public string Value
        {
            get => _value;
            set => this.RaiseAndSetIfChanged(ref _value, value);
        }

        /// <summary>
        /// 字段是否为必填项
        /// </summary>
        public bool IsRequired { get; }

        public FieldViewModel(string title, string key, string defaultValue, bool isRequired)
        {
            Title = title;
            Key = key;
            Value = defaultValue;
            IsRequired = isRequired;
        }
    }
}    