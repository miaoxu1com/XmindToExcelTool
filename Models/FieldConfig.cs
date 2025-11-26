namespace XmindToExcelTool.Models
{
    /// <summary>
    /// 表示YAML配置文件中的字段配置
    /// </summary>
    public class FieldConfig
    {
        /// <summary>
        /// 字段显示名称
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 字段键名
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// 字段默认值
        /// </summary>
        public string DefaultValue { get; set; }

        /// <summary>
        /// 字段是否为必填项
        /// </summary>
        public bool IsRequired { get; set; }
    }
}    