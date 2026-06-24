using Siia.Model.Infrastructure;
using Siia.Model.WMModel.Client;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.SiiaWM.Client
{
    /// <summary>
    /// 经销商登录逻辑
    /// </summary>
    public interface IClientService
    {
        /// <summary>
        /// 使用经销商编号和密码，获取token，如果能获取到微码token，则账号密码正确
        /// </summary>
        /// <param name="loginTO"></param>
        /// <returns></returns>
        Task<RespondView<ClientInfo>> clientLogin(ClientLoginTO loginTO);

        /// <summary>
        /// 获取经销商信息
        /// </summary>
        /// <param name="ClientCode"></param>
        /// <returns></returns>
        Task<RespondView<ClientInfo>> ClientInfo(string ClientCode);
    }
}
