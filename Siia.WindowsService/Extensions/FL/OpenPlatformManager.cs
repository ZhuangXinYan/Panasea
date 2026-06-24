using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Quartz.Util;
using Siia.WindowsService.Extensions.FL.Dto;
using Siia.WindowsServices.Extensions.FL.Dto;
using Siia.WindowsServices.Extensions.VM;

namespace Siia.WindowsServices.Extensions.FL
{
    public class OpenPlatformManager : IOpenPlatformManager
    {
        private readonly AuthConfig _config;
        private readonly ITokenManager _tokenManager;
        private readonly IHttpManager _httpManager;

        public OpenPlatformManager(AuthConfig config, ITokenManager tokenManager, IHttpManager httpManager)
        {
            _config = config ?? throw new ArgumentNullException(nameof(config));
            _tokenManager = tokenManager ?? throw new ArgumentNullException(nameof(tokenManager));
            _httpManager = httpManager ?? throw new ArgumentNullException(nameof(httpManager));
        }

        /// <summary>
        /// 获取会员获得积分记录分页列表
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<Page<GetIncomeRecordResponseDto>>> GetPointsRecordPageAsync(GetIncomePageRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}Points/GetRecordPage?{QueryStringHelper.BuildQuery(requestDto, Encoding.UTF8)}";
            return await _httpManager.CallServiceAsync<FLResult<Page<GetIncomeRecordResponseDto>>>(url, token?.accessToken);
        }

        /// <summary>
        /// 获取会员获得积分记录列表
        /// </summary>
        /// <param name="memberId"></param>
        /// <param name="openId"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="qrcode"></param>
        /// <returns></returns>
        public async Task<FLResult<List<GetIncomeRecordResponseDto>>> GetPointsRecordAsync(int? memberId, string openId, string phoneNumber, string qrcode)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}Points/GetRecord?";
            if (memberId != null && memberId.HasValue && memberId.Value > 0 && memberId.Value <= int.MaxValue)
            {
                url += $"memberId={memberId}";
            }
            if (!string.IsNullOrWhiteSpace(openId))
            {
                if(url.EndsWith('?')) url += $"openId={openId}";
                else url += $"&openId={openId}";               
            }
            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                if (url.EndsWith('?')) url += $"phoneNumber={phoneNumber}";
                else url += $"&phoneNumber={phoneNumber}";
            }
            if (!string.IsNullOrWhiteSpace(qrcode))
            {
                if (url.EndsWith('?')) url += $"qrcode={qrcode}";
                else url += $"&qrcode={qrcode}";
            }
            return await _httpManager.CallServiceAsync<FLResult<List<GetIncomeRecordResponseDto>>>(url, token?.accessToken);
        }

        /// <summary>
        /// 根据OpenId获取会员信息
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="wechatSourceType"></param>
        /// <returns></returns>
        public async Task<FLResult<GetMesberByOpenIdResponseDto>> GetMemberByOpenIdAsync(string openId, WechatSourceTypeEnum wechatSourceType = WechatSourceTypeEnum.小程序)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}member/getByOpenId?openId={openId}&wechatSourceType={(int)wechatSourceType}";
            return await _httpManager.CallServiceAsync<FLResult<GetMesberByOpenIdResponseDto>>(url, token?.accessToken);
        }

        /// <summary>
        /// 获取会员信息
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <param name="openId"></param>
        /// <param name="openIdType"></param>
        /// <returns></returns>
        public async Task<FLResult<GetMesberResponseDto>> GetMemberAsync(string phoneNumber, string openId, WechatSourceTypeEnum? openIdType)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}member/get?";
            if (!string.IsNullOrWhiteSpace(phoneNumber))
            {
                if (url.EndsWith('?')) url += $"phoneNumber={phoneNumber}";
                else url += $"&phoneNumber={phoneNumber}";
            }
            if (!string.IsNullOrWhiteSpace(openId))
            {
                if (url.EndsWith('?')) url += $"openId={openId}";
                else url += $"&openId={openId}";
            }
            if (openIdType != null && openIdType.HasValue)
            {
                if (url.EndsWith('?')) url += $"openIdType={(int)openIdType.Value}";
                else url += $"&openIdType={(int)openIdType.Value}";
            }
            return await _httpManager.CallServiceAsync<FLResult<GetMesberResponseDto>>(url, token?.accessToken);
        }

        /// <summary>
        /// 获取门店获得积分记录分页列表
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<Page<GetStoreIntegralDetailPageListResponseDto>>> GetStoreIntegralDetailPageListAsync(StorePointsDeductionRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}store/GetStoreIntegralDetailPageList?{QueryStringHelper.BuildQuery(requestDto, Encoding.UTF8)}";
            return await _httpManager.CallServiceAsync<FLResult<Page<GetStoreIntegralDetailPageListResponseDto>>>(url, token?.accessToken);
        }

        /// <summary>
        /// 获取会员分页列表
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<Page<MemberQueryListResponseDto>>> MemberQueryListAsync(MemberQueryListRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}member/queryList";
            return await _httpManager.CallServiceAsync<FLResult<Page<MemberQueryListResponseDto>>, MemberQueryListRequestDto>(requestDto, url, token?.accessToken);
        }

        /// <summary>
        /// 会员积分扣除
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<dynamic>> PointsDeductionAsync(PointsDeductionRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            var url = _config.openplatform + "points/deduction";
            return await _httpManager.CallServiceAsync<FLResult<dynamic>, PointsDeductionRequestDto>(requestDto, url, token?.accessToken);
        }

        /// <summary>
        /// 获取门店分页列表
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<Page<QueryStoreListResponseDto>>> QueryStoreListAsync(QueryStoreListRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            string url = $"{_config.openplatform}store/queryStoreList?{QueryStringHelper.BuildQuery(requestDto, Encoding.UTF8)}";
            return await _httpManager.CallServiceAsync<FLResult<Page<QueryStoreListResponseDto>>>(url, token?.accessToken);
        }

        /// <summary>
        /// 门店积分补偿
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<dynamic>> StorePointsCompensationAsync(StorePointsCompensationRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            var url = _config.openplatform + "store/pointsCompensation";
            return await _httpManager.CallServiceAsync<FLResult<dynamic>,  StorePointsCompensationRequestDto> (requestDto, url, token?.accessToken);
        }

        /// <summary>
        /// 门店积分扣除
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<FLResult<dynamic>> StorePointsDeductionAsync(StorePointsDeductionRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheOpenPlatformTokenAsync();
            var url = _config.openplatform + "store/pointsDeduction";
            return await _httpManager.CallServiceAsync<FLResult<dynamic>, StorePointsDeductionRequestDto>(requestDto, url, token?.accessToken);
        }
    }
}
