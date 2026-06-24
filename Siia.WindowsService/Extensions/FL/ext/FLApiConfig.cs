using Google.Protobuf.WellKnownTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.ext
{
    public static class FLApiConfig
    {
        /// <summary>
        /// 查询门店获得积分记录分页接口
        /// </summary>
        [Method("Get")]
        public static string Store_GetStoreIntegralDetailPageList = "Store/GetStoreIntegralDetailPageList";
        /// <summary>
        /// 查询门店使用积分记录分页接口
        /// </summary>
        [Method("Get")]
        public static string Store_GetUsedStoreIntegralDetailPageList = "Store/GetUsedStoreIntegralDetailPageList";
        /// <summary>
        /// 获取会员积分记录接口
        /// </summary>
        [Method("Get")]
        public static string Points_GetRecord = "Points/GetRecord";
        /// <summary>
        /// 获取会员积分记录分页接口
        /// </summary>
        [Method("Get")]
        public static string Points_GetRecordPage = "Points/GetRecordPage";

        public static string GetHttpMothed(this string key)
        {
            var field = typeof(FLApiConfig).GetField(key);
            var attrs = field.GetCustomAttributes(typeof(MethodAttribute), false);
            if (attrs != null && attrs.Length > 0)
            {
                var attr = (MethodAttribute)attrs.FirstOrDefault(p=>p.GetType() == typeof(MethodAttribute));
                return attr.Method;
            }
            return null;
        }
    }
}
