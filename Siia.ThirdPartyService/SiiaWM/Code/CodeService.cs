using Siia.Model.WMModel.Code;
using Siia.Model.WMModel.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.SiiaWM.Code
{
    public class CodeService : ICodeService, AutofacIoc.ITransientDependency
    {
        #region IOC

        private readonly IWMHttpService httpService;

        public CodeService(IWMHttpService httpService)
        {
            this.httpService = httpService;
        }

        #endregion

        #region 防伪查询

        /// <summary>
        /// 防伪查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<VMRespondView<SecurityQueryRespond>> SecurityQuery(SecurityQueryRequest request)
        {
            return await this.httpService.PostAsync<SecurityQueryRequest, VMRespondView<SecurityQueryRespond>>("/security/api/SecurityCode/SecurityQueryQrCode", request);
        }

        #endregion

        #region 出库

        /// <summary>
        /// 多产品出库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<VMRespondView<dynamic>> BillOut(OutStoreRequest request)
        {
            return await this.httpService.PostAsync<OutStoreRequest, VMRespondView<dynamic>>("/lgs/api/OutStoreOrder/OutInStores", request);
        }


        #endregion
    }
}
