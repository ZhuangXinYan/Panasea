using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    /// <summary>
    /// 经销商
    /// </summary>
    public class AddClientRequestDto
    {
        /// <summary>
        /// 代码
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string clientName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessOrgId { get; set; }
        /// <summary>
        /// 上级经销商
        /// </summary>
        public int parentId { get; set; }
        /// <summary>
        /// 联系人
        /// </summary>
        public string linkman { get; set; }
        /// <summary>
        /// 联系电话
        /// </summary>
        public string telephone { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 营业执照编号
        /// </summary>
        public string businessNumber { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string distinctName { get; set; }
        /// <summary>
        /// 地址
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 销售主管
        /// </summary>
        public string salesLeader { get; set; }
        /// <summary>
        /// 销售经理
        /// </summary>
        public string salesManager { get; set; }
        /// <summary>
        /// 销售区域经理
        /// </summary>
        public string salesAreaManager { get; set; }
        /// <summary>
        /// 销售用户id
        /// </summary>
        public int? salesUserId { get; set; }
        /// <summary>
        /// 销售用户名称
        /// </summary>
        public string salesUserName { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 街道
        /// </summary>
        public string streetName { get; set; }
        /// <summary>
        /// 街道代码
        /// </summary>
        public string streetCode { get; set; }
        /// <summary>
        /// 省份代码
        /// </summary>
        public string provinceCode { get; set; }
        /// <summary>
        /// 城市代码
        /// </summary>
        public string cityCode { get; set; }
        /// <summary>
        /// 区域代码
        /// </summary>
        public string distinctCode { get; set; }
        /// <summary>
        /// 省区名称，对应组织机构中的名称
        /// </summary>
        public string businessOrgName { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        public string clientUserName { get; set; }
        /// <summary>
        /// 密码
        /// </summary>
        public string passwordHash { get; set; }
        /// <summary>
        /// 经销商用户的id
        /// </summary>
        public int? userId { get; set; }
        /// <summary>
        /// 代理区域
        /// </summary>
        public List<ClientAgentAreaListItem> clientAgentAreaList { get; set; }
        /// <summary>
        /// 业务人员
        /// </summary>
        public List<int> userIds { get; set; }

        public ClientExtendFields extendFields { get; set; }
    }

    public class ClientAgentAreaListItem
    {
        /// <summary>
        /// 经销商编号
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 经销商名称
        /// </summary>
        public string clientName { get; set; }
        /// <summary>
        /// 区域编号，城市id
        /// </summary>
        public string fAreaCode { get; set; }
        /// <summary>
        /// 区域名称
        /// </summary>
        public string fAreaName { get; set; }
        /// <summary>
        /// 经销商父编号
        /// </summary>
        public string fPreCode { get; set; }
        /// <summary>
        /// 区域级别
        /// </summary>
        public int? fLevel { get; set; }
    }

}
