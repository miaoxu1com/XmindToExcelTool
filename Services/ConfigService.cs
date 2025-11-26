using System.IO;
using System.Threading.Tasks;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace XmindToExcelTool.Services
{
    /// <summary>
    /// 配置服务实现，使用YAML格式读写配置文件
    /// </summary>
    public class ConfigService : IConfigService
    {
        /// <inheritdoc/>
        public async Task<Models.ConfigFile> LoadConfigAsync(string path)
        {
            try
            {
                using var reader = new StreamReader(path);
                var deserializer = new DeserializerBuilder()
                    .WithNamingConvention(CamelCaseNamingConvention.Instance)
                    .Build();
                
                return await Task.Run(() => deserializer.Deserialize<Models.ConfigFile>(reader));
            }
            catch (FileNotFoundException)
            {
                // 文件不存在，返回空配置
                return new Models.ConfigFile();
            }
        }

        /// <inheritdoc/>
        public async Task SaveConfigAsync(Models.ConfigFile config, string path)
        {
            var serializer = new SerializerBuilder()
                .WithNamingConvention(CamelCaseNamingConvention.Instance)
                .Build();
            
            using var writer = new StreamWriter(path);
            await Task.Run(() => serializer.Serialize(writer, config));
        }
    }
}    