using System.Collections.Generic;
using System.Threading.Tasks;
using ClosedXML.Excel;

namespace XmindToExcelTool.Services
{
    /// <summary>
    /// Excel生成服务
    /// </summary>
    public class ExcelGeneratorService
    {
        /// <summary>
        /// 生成Excel测试案例文件
        /// </summary>
        /// <param name="testCases">测试用例数据</param>
        /// <param name="outputPath">输出路径</param>
        /// <param name="additionalFields">额外字段</param>
        public async Task GenerateExcelAsync(List<Dictionary<string, string>> testCases, 
            string outputPath, Dictionary<string, string> additionalFields)
        {
            await Task.Run(() =>
            {
                using var workbook = new XLWorkbook();
                var worksheet = workbook.Worksheets.Add("测试用例");

                // 设置表头
                var row = 1;
                var col = 1;

                // 添加额外字段作为表头
                foreach (var field in additionalFields)
                {
                    worksheet.Cell(row, col).Value = field.Key;
                    col++;
                }

                // 添加标准测试用例字段
                var standardFields = new[] { "标题", "前置条件", "测试步骤", "预期结果", "优先级", "编写人", "标签" };
                foreach (var field in standardFields)
                {
                    worksheet.Cell(row, col).Value = field;
                    col++;
                }

                // 填充数据
                row = 2;
                foreach (var testCase in testCases)
                {
                    col = 1;

                    // 添加额外字段值
                    foreach (var field in additionalFields)
                    {
                        worksheet.Cell(row, col).Value = field.Value;
                        col++;
                    }

                    // 添加标准测试用例字段值
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("Title", "");
                    col++;
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("Precondition", "");
                    col++;
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("Steps", "");
                    col++;
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("ExpectedResult", "");
                    col++;
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("Priority", "");
                    col++;
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("Author", "");
                    col++;
                    worksheet.Cell(row, col).Value = testCase.GetValueOrDefault("Tags", "");
                    col++;

                    row++;
                }

                // 保存文件
                workbook.SaveAs(outputPath);
            });
        }
    }
}    