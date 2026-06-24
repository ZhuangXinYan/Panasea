using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.WeChat
{
    public interface IWeChatService
    {
        #region JSSDK

        /// <summary>
        /// appid
        /// </summary>
        /// <returns></returns>
        string GetAppId();

        /// <summary>
        /// 获取签名
        /// </summary>
        /// <param name="url"></param>
        /// <param name="timestamp"></param>
        /// <returns></returns>
        Task<string> GetSignature(string url, long timestamp);

        #endregion

        /// <summary>
        /// 是否是微信浏览器
        /// </summary>
        /// <returns></returns>
        bool ISWX(string UserAgent);

        #region 获取openid

        /// <summary>
        ///  对页面是否要用授权 用snsapi_base方式 获取Code Appid是微信应用id
        /// </summary>
        /// <param name="Appid"></param>
        /// <param name="redirect_uri"></param>
        /// <returns></returns>
        string GetCodeUrl(string redirect_uri);

        /// <summary>
        /// 用微信回传的Code换取用户的基本信息
        /// </summary>
        /// <param name="Code"></param>
        /// <returns></returns>
        Task<WeChatUserInfo> GetWeChatUserInfo(string Code);

        #endregion
    }
}
