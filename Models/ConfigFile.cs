using System.Collections.Generic;

namespace XmindToExcelTool.Models
{
    /// <summary>
    /// 表示完整的YAML配置文件
    /// </summary>
    public class ConfigFile
    {
        /// <summary>
        /// 字段配置列表
        /// </summary>
        public List<FieldConfig> Fields { get; set; } = new List<FieldConfig>();

        /// <summary>
        /// Excel输出路径
        /// </summary>
        public string OutputPath { get; set; } = "TestCases.xlsx";
    }
}    