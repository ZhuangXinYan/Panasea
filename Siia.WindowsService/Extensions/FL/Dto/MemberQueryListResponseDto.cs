using System;
using System.Collections.Generic;
using System.Text;

namespace Siia.WindowsService.Extensions.FL.Dto
{
    public class MemberQueryListResponseDto
    {
        public int MemberId { get; set; }
        public string NickName { get; set; }
        public string UserName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? BirthDate { get; set; }
        public int? Gender { get; set; }
        public int? SourceType { get; set; }
        public string SourceTypeDesc { get; set; }
        public string ChannelSource { get; set; }
        public DateTime? RegisterDate { get; set; }
        public string LevelName { get; set; }
        public int? TotalPoints { get; set; }
        public int? UsedPoints { get; set; }
        public int? AvailablePoints { get; set; }
        public int? MemberStatus { get; set; }
        public string ProvinceName { get; set; }
        public string CityName { get; set; }
        public string AreaName { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public string ClientName { get; set; }
        public string StoreName { get; set; }
        public string PromotersName { get; set; }
    }
}
