using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class ClientPageResponseDto:LgsBaseResponseDto
    {
        public new PageResponse<ClientEntity> data { get; set; }
    }

    public class ClientResponseDto : LgsBaseResponseDto
    {
        public new ClientEntity data { get; set; }
    }

    public class ClientEntity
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
        public string businessOrgId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int parentId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string linkman { get; set; }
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
        public string address { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesLeader { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesManager { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesAreaManager { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? salesUserId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string salesUserName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string description { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string streetName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string streetCode { get; set; }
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
        public string businessOrgName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string parentName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? userId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientUserName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public List<ClientAgentArea> clientAgentAreaList { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientArera { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessPersons { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string tureNames { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string phones { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public object userIds { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ClientExtendFields extendFields { get; set; }
    }

    public class ClientExtendFields
    {
        public string authorization { get; set; }
    }

    public class ClientAgentArea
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
        public string fAreaCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string fAreaName { get; set; }
    }
}
