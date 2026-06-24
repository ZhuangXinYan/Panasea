using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.ThirdPartyService.SiiaWM
{
    public class SiiaInterConfig
    {
        /// <summary>
        /// client_Id
        /// </summary>
        public string client_Id { get; set; }

        /// <summary>
        /// client_Secret
        /// </summary>
        public string client_Secret { get; set; }

        /// <summary>
        /// Base_Url
        /// </summary>
        public string Base_Url { get; set; }

        /// <summary>
        /// authorizeUri
        /// </summary>
        public string authorizeUri { get; set; }

        /// <summary>
        /// grant_type
        /// </summary>
        public string grant_type { get; set; }

    }


    public class SiiaInterUserConfig : SiiaInterConfig
    {
        public string UserName { get; set; }

        public string Password { get; set; }

        public string CustomCode { get; set; }
    }


    public static class SiiaInterConfigOP
    {
        public static SiiaInterUserConfig config { get; private set; }

        public static void SetSiiaConfig(SiiaInterUserConfig _config)
        {
            config = _config;
        }

    }
}
