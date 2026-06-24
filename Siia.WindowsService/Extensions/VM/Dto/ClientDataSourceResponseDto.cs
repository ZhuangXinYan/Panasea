using System.Collections.Generic;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class ClientDataSourceResponseDto: LgsBaseResponseDto
    {
        public new IEnumerable<ClientDataSource> data { get; set; }
    }

    public class ClientDataSource
    {
        public string value { get; set; }
        public string text { get; set; }
    }
}
