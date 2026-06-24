using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.IO;
using System.Linq;

namespace Siia.WindowsServices.Extensions
{
    /// <summary>
    /// appsetting辅助类
    /// </summary>
    public class AppSettingsConfig
    {
        public static IConfiguration Configuration { get; set; }
        private static object obj = new object();

        public AppSettingsConfig(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        /// <summary>
        /// 链接字符串
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        public static string GetConnectionString(string name)
        {
            return Configuration.GetConnectionString(name);
        }

        /// <summary>
        /// 设置appsettings
        /// </summary>
        /// <param name="node"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        public static void SetValue(string node, string key, string value)
        {
            lock (obj)
            {
                string contentPath = Directory.GetCurrentDirectory() + @"\";
                var filePath = contentPath + "appsettings.json";
                JObject jsonObject;
                using (var file = new StreamReader(filePath))
                {
                    using var reader = new JsonTextReader(file);
                    jsonObject = (JObject)JToken.ReadFrom(reader);
                    jsonObject[node][key] = value;
                }
                using var writer = new StreamWriter(filePath);
                using JsonTextWriter jsonwriter = new JsonTextWriter(writer);
                jsonObject.WriteTo(jsonwriter);
            }
        }

        /// <summary>
        /// 封装要操作的字符
        /// </summary>
        /// <param name="sections">节点配置</param>
        /// <returns></returns>
        public static string GetValue(params string[] sections)
        {
            try
            {
                if (sections.Any())
                {
                    return Configuration[string.Join(":", sections)];
                }
            }
            catch (Exception) { }
            return "";
        }

        /// <summary>
        /// 递归获取配置信息数组
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sections"></param>
        /// <returns></returns>
        public static T GetEntity<T>(string sections)
        {
            T s = Activator.CreateInstance<T>();
            Configuration.Bind(sections, s);
            return s;
        }
    }
}
