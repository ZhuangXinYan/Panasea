using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.MobileWeb.Model
{
    /// <summary>
    /// 任务时间设置
    /// </summary>
    public class JobSetting
    {
        /// <summary>
        /// 域名
        /// </summary>
        public string Domain { get; set; }

        /// <summary>
        /// 自检
        /// </summary>
        public int HealthCheck { get; set; } = 10;

        /// <summary>
        /// 发货服务
        /// </summary>
        public int OutBill { get; set; } = 5;

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool UseJob { get; set; } = false;

        /// <summary>
        /// 入库
        /// </summary>
        public int PutDepot { get; set; } = 5;
    }

    public class StatusView
    {

        public string Status { get; set; }
    }
}
