using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.ThirdPartyService.Email
{
    public class EmailConfig
    {
        public static EmailSet emailSet { get; private set; }

        public static void SetEmailSendConfig(EmailSet set)
        {
            if (set == null)
            {
                throw new Exception("邮件配置有误");
            }

            emailSet = set;
        }

    }
}
