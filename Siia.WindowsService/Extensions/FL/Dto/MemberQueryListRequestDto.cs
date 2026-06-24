using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class MemberQueryListRequestDto:FLPageRequestDto
    {
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? StartBirthDate { get; set; }
        public DateTime? EndBirthDate { get; set; }
        public int? Gender { get; set; }
        public int? SourceType { get; set; }
        public string ChannelSource { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int? MemberStatus { get; set; }
        public int? ProvinceId { get; set; }
        public int? CityId { get; set; }
        public int? ClientId { get; set; }
        public int? StoreId { get; set; }
        public int? PromoterId { get; set; }
    }
}
