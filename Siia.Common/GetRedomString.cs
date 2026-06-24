using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Siia.Common
{
    public class GetRandomString
    {
        /// <summary>
        /// 获取随机字符串
        /// </summary>
        /// <returns></returns>
        public static string GetString()
        {
            var index = new Random().Next(5, 9);

            var result = string.Empty;

            IEnumerable<string> CodeList = new List<string>() { "0", "1", "2", "3", "4", "5", "6", "7", "8", "9",
            "A", "B", "C", "D", "E", "F", "G", "H", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z"};

            for (int i = 0; i < index; i++)
            {
                result += string.Join("", CodeList.OrderBy(p => Guid.NewGuid()).Take(4));
            }

            return result;
        }

        /// <summary>
        /// 获取时间戳
        /// </summary>
        /// <returns></returns>
        public static string GetTimeStamp()
        {
            TimeSpan ts = DateTime.UtcNow - new DateTime(1970, 1, 1, 0, 0, 0, 0);
            return Convert.ToInt64(ts.TotalSeconds).ToString();
        }


        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="parames"></param>
        /// <returns></returns>
        public static string GetSignature(Dictionary<string, string> parames, string privateKey)
        {
            if (parames == null || !parames.Any())
            {
                return null;
            }

            var connectStr = "&@#";

            IDictionary<string, string> sortedParams = new SortedDictionary<string, string>(parames);

            var result = string.Join(connectStr, sortedParams.Select(p => $"{p.Key}={p.Value}"));

            return GetSignature(result.Replace("_", "."), privateKey);
        }


        /// <summary>
        /// 加密
        /// </summary>
        /// <param name="strText"></param>
        /// <param name="strKey"></param>
        /// <returns></returns>
        private static string GetSignature(string strText, string strKey)
        {
            string result = "";
            //进行HmacSHA1加密
            byte[] byteText = new HMACSHA1(Encoding.UTF8.GetBytes(strKey)).ComputeHash(Encoding.UTF8.GetBytes(strText));
            //进行Base64加密
            result = Convert.ToBase64String(byteText);
            return result;
        }
    }
}
