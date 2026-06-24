using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace Siia.WindowsServices.Extensions
{
    public class QueryStringHelper
    {
        /// <summary>
        /// 组装普通文本请求参数。
        /// </summary>
        /// <param name="parameters">Key-Value形式请求参数字典</param>
        /// <returns>URL编码后的请求数据</returns>
        public static string BuildQuery(IDictionary<string, string> parameters, Encoding encode, bool hasParam = false)
        {
            if (parameters == null || !parameters.Any())
                return null;
            StringBuilder postData = new StringBuilder();
            IEnumerator<KeyValuePair<string, string>> dem = parameters.GetEnumerator();
            while (dem.MoveNext())
            {
                string name = dem.Current.Key;
                string value = dem.Current.Value;
                // 忽略参数名或参数值为空的参数
                if (!string.IsNullOrEmpty(name))//&& !string.IsNullOrEmpty(value)
                {
                    if (hasParam)
                    {
                        postData.Append("&");
                    }
                    postData.Append(name);
                    postData.Append("=");
                    Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                    if (Equals(encode, Encoding.GetEncoding("gb2312")))
                    {
                        postData.Append(HttpUtility.UrlEncode(value, encode));
                    }
                    else if (Equals(encode, Encoding.GetEncoding("utf-8")))
                    {
                        postData.Append(HttpUtility.UrlEncode(value, encode));
                    }
                    else
                    {
                        postData.Append(value);
                    }
                    hasParam = true;
                }
            }
            return postData.ToString();
        }

        public static string BuildQuery<T>(T entity, Encoding encode)
        {   
            var properties = entity.GetType().GetProperties();
            var parameters = new Dictionary<string, string>();
            foreach (var property in properties)
            {
                var value = property.GetValue(entity);
                if (value != null)
                {
                    parameters.Add(property.Name, value.ToString());
                }
            }
            return BuildQuery(parameters, encode);

        }
    }
}
