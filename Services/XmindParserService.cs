using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace XmindToExcelTool.Services
{
    /// <summary>
    /// XMind文件解析服务
    /// </summary>
    public class XmindParserService
    {
        /// <summary>
        /// 从XMind文件中提取测试信息
        /// </summary>
        /// <param name="filePath">XMind文件路径</param>
        /// <returns>测试信息字典列表</returns>
        public async Task<List<Dictionary<string, string>>> ParseXmindFileAsync(string filePath)
        {
            var result = new List<Dictionary<string, string>>();
            
            XDocument doc = XDocument.Load(filePath);
            
            foreach (var topic in doc.Descendants("topic"))
            {
                var testCase = new Dictionary<string, string>
                {
                    { "Title", topic.Attribute("title")?.Value ?? "" },
                    { "Steps", topic.Element("steps")?.Value ?? "" },
                    { "ExpectedResult", topic.Element("expected")?.Value ?? "" }
                };
                result.Add(testCase);
            }
            
            return await Task.FromResult(result);
        }
    }
}