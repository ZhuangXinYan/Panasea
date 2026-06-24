using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Common.WeChat
{
    public class JSSDKHelp
    {

        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="timestamp"></param>
        /// <param name="url"></param>
        /// <param name="jsapiticket"></param>
        /// <returns></returns>
        private static string GetSignature(int timestamp, string url, string jsapiticket)
        {
            string nonceStr = "BEIKANGXI_WORKWECHAT_NONCESTR";

            string str = "jsapi_ticket=" + jsapiticket + "&noncestr=" + nonceStr + "&timestamp=" + timestamp + "&url=" + url;
            string signature = SHA1(str).ToLower();

            return signature;
        }

        private static string SHA1(string text)
        {
            byte[] cleanBytes = Encoding.Default.GetBytes(text);
            byte[] hashedBytes = System.Security.Cryptography.SHA1.Create().ComputeHash(cleanBytes);
            return BitConverter.ToString(hashedBytes).Replace("-", "");
        }

        public static JSSDKConfigView GetJSSDKConfig(string url, string ticket)
        {
            DateTime startTime = TimeZoneInfo.ConvertTimeToUtc(new DateTime(1970, 1, 1));
            int timestamp = (int)(DateTime.UtcNow - startTime).TotalSeconds;

            return new JSSDKConfigView()
            {
                nonceStr = "BEIKANGXI_WORKWECHAT_NONCESTR",
                signature = GetSignature(timestamp, url, ticket),
                timestamp = timestamp
            };
        }
    }

    public class JSSDKConfigView
    {


        public int timestamp { get; set; }

        public string nonceStr { get; set; }


        public string signature { get; set; }

    }
}
