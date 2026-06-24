using System;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class StoreResponseDto : LgsBaseResponseDto
    {
        public new PageResponse<Store> data { get; set; }
    }

    public class Store
    {
        /// <summary>
        /// 
        /// </summary>
        public int? storeCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string storeName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? clientId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? distributorId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string distributorName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? businessOrgId { get; set; }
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
        public int? status { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessNumber { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string storeArea { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string provinceName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string cityName { get; set; }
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
        public string longitude { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string latitude { get; set; }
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
        public int? userId { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string storeUserName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string client_ClientName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool? isDeleted { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime? updatedTime { get; set; }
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
        public dynamic userIds { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? storeSourceType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string unitName { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string legalPerson { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessTerm { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string businessPlace { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int? id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public ExtendFields extendFields { get; set; }
    }
}
