using System.Threading.Tasks;
using Siia.WindowsServices.Extensions.FL.Dto;
using Siia.WindowsServices.Extensions.VM.Dto;

namespace Siia.WindowsServices.Extensions.VM
{
    public interface ITokenManager
    {
        Task<TokenResponseDto> GetClientTokenAsync();
        Task<TokenResponseDto> GetCacheClientTokenAsync();
        Task<TokenResponseDto> GetUPDTokenAsync(string userName = null, string password = null);
        Task<TokenResponseDto> GetCacheUPDTokenAsync(string userName = null, string password = null);
        Task<AuthUserInfoResponseDto> GetUserInfoAsync(string token);

        Task<FLTokenResponseDto> GetCacheOpenPlatformTokenAsync();
    }
}
