using System.Threading.Tasks;

namespace XmindToExcelTool.Services
{
    /// <summary>
    /// 配置服务接口，负责读取和保存配置
    /// </summary>
    public interface IConfigService
    {
        /// <summary>
        /// 加载配置文件
        /// </summary>
        /// <param name="path">配置文件路径</param>
        /// <returns>配置文件对象</returns>
        Task<Models.ConfigFile> LoadConfigAsync(string path);

        /// <summary>
        /// 保存配置文件
        /// </summary>
        /// <param name="config">配置文件对象</param>
        /// <param name="path">配置文件路径</param>
        Task SaveConfigAsync(Models.ConfigFile config, string path);
    }
}    