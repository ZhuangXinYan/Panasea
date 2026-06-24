using Siia.Model.WMModel.Code;
using Siia.Model.WMModel.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.ThirdPartyService.SiiaWM.Code
{
    public interface ICodeService
    {
        /// <summary>
        /// 防伪查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<VMRespondView<SecurityQueryRespond>> SecurityQuery(SecurityQueryRequest request);

        /// <summary>
        /// 多产品出库
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<VMRespondView<dynamic>> BillOut(OutStoreRequest request);

    }
}
