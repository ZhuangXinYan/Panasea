using Microsoft.Extensions.Configuration;
using Siia.Model.Infrastructure;
using Siia.Model.WMModel.Client;
using Siia.Model.WMModel.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.SiiaWM.Client
{
    /// <summary>
    /// 经销商登录逻辑
    /// </summary>
    public class ClientService : IClientService, AutofacIoc.ITransientDependency
    {
        #region IOC

        private readonly IWMHttpService httpService;
        private readonly IConfiguration configuration;

        public ClientService(
            IWMHttpService httpService,
            IConfiguration configuration
            )
        {
            this.httpService = httpService;
            this.configuration = configuration;
        }

        #endregion

        /// <summary>
        /// 使用经销商编号和密码，获取token，如果能获取到微码token，则账号密码正确
        /// </summary>
        /// <param name="loginTO"></param>
        /// <returns></returns>
        public async Task<RespondView<ClientInfo>> clientLogin(ClientLoginTO loginTO)
        {
            //参数配置
            var dic = new Dictionary<string, string>
            {
                {"client_id", this.configuration["clientLoginSetting:client_id"]??SiiaInterConfigOP.config.client_Id},
                {"client_secret", this.configuration["clientLoginSetting:client_secret"]?? SiiaInterConfigOP.config.client_Secret},
                { "grant_type", "password" },
                { "username", loginTO.ClientCode},
                { "password", loginTO.PassWord},
                { "customer_code", SiiaInterConfigOP.config.CustomCode ?? String.Empty}
            };

            var _token = await this.httpService.GetSiiaToken(dic);

            var _status = string.IsNullOrWhiteSpace(_token?.access_token);

            if (!_status)
            {
                return new RespondView<ClientInfo>(_status, "账号密码有误");
            }

            var _client = await this.ClientInfo(loginTO?.ClientCode);

            _status = (_client?.Data != null);

            return new RespondView<ClientInfo>(_status, _status ? "登录成功" : "账号密码有误", _client?.Data);
        }

        //使用编号获取经销商信息

        /// <summary>
        /// 获取经销商信息
        /// </summary>
        /// <param name="ClientCode"></param>
        /// <returns></returns>
        public async Task<RespondView<ClientInfo>> ClientInfo(string ClientCode)
        {
            var url = $"/lgs/api/Client/GetClientByName?name={(ClientCode ?? string.Empty)}&type=1";
            var result = await this.httpService.GetAsync<VMRespondView<IEnumerable<ClientInfo>>>("");

            var _client = result?.data?.FirstOrDefault(p => p.clientCode == ClientCode);

            return new RespondView<ClientInfo>(_client != null, "", _client);
        }

    }
}
