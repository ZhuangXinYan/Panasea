using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.Model.SiiaInterFace.Infrastructure
{
    public class FLSiiaToken
    {
        public bool isSuccess { get; set; }
        public int code { get; set; }
        public string message { get; set; }
        public FLSiiaTokenResult result { get; set; }
    }

    public class FLSiiaTokenResult
    {
        public int expiresIn { get; set; }
        public string accessToken { get; set; }
    }


    public class FLAuthRequest
    {
        public string appId { get; set; }
        public string secret { get; set; }
        public int userId { get; set; }
    }
}
