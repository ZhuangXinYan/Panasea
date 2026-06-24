using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class UpdateClientRequestDto
    {
        /// <summary>
        /// 
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientUserName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientPassword { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientArera { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessOrgName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessNumber { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string province { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string city { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string distinctName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string streetName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string address { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string linkman { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string areaCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string telephone { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string mobile { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string persons { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesLeader { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesAreaManager { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string provinceCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string cityCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string distinctCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string streetCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ClientAgentArea> clientAgentAreaList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessOrgId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string passwordHash { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fAreaName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string SalesUserName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ClientExtendFields extendFields { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<string> UserIds { get; set; }
    }
}
