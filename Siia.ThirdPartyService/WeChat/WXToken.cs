using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.ThirdPartyService.Model.WeChat
{
    public class WXToken
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
    }

    public class jsapiTicketEntity
    {
        public string ticket { get; set; }
        public int expires_in { get; set; }
    }

    public class WeChatSetting
    {
        public string appid { get; set; }

        public string secret { get; set; }
    }

    public static class WeChatConfig
    {
        public static WeChatSetting setting { get; set; }


        public static void SetConfig(WeChatSetting set)
        {
            if (set == null)
            {
                throw new Exception("微信配置有误");
            }

            setting = set;
        }
    }
}
