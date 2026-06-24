using System.Collections.Generic;

namespace Siia.WindowsServices.Extensions.VM.Dto
{
    public class GetClientByNameResponse:LgsBaseResponseDto
    {
        public new List<Client> data { get; set; }
    }

    public  class Client 
    {    
        /// <summary>
        /// 
        /// </summary>
        public long id { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string clientName { get; set; }
    }
}
