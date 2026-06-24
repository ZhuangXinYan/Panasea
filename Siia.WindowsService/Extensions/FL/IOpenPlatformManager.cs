using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using Siia.WindowsService.Extensions.FL.Dto;
using Siia.WindowsServices.Extensions.FL.Dto;

namespace Siia.WindowsServices.Extensions.FL
{
    public interface IOpenPlatformManager
    {
        /// <summary>
        /// 查询门店分页列表
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<Page<QueryStoreListResponseDto>>> QueryStoreListAsync(QueryStoreListRequestDto requestDto);

        /// <summary>
        /// 门店积分补偿
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<dynamic>> StorePointsCompensationAsync(StorePointsCompensationRequestDto requestDto);

        /// <summary>
        /// 门店积分扣除
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<dynamic>> StorePointsDeductionAsync(StorePointsDeductionRequestDto requestDto);

        /// <summary>
        /// 获取门店获得积分记录分页接口
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<Page<GetStoreIntegralDetailPageListResponseDto>>> GetStoreIntegralDetailPageListAsync(StorePointsDeductionRequestDto requestDto);


        /// <summary>
        /// 获取会员分页列表
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<Page<MemberQueryListResponseDto>>> MemberQueryListAsync(MemberQueryListRequestDto requestDto);

        /// <summary>
        /// 根据 OpenId 获取会员信息
        /// </summary>
        /// <param name="openId"></param>
        /// <param name="wechatSourceType"></param>
        /// <returns></returns>
        Task<FLResult<GetMesberByOpenIdResponseDto>> GetMemberByOpenIdAsync(string openId, WechatSourceTypeEnum wechatSourceType = WechatSourceTypeEnum.小程序);

        /// <summary>
        /// 获取会员信息
        /// OpenID和PhoneNumber至少有一个字段不为空
        /// </summary>
        /// <param name="phoneNumber"></param>
        /// <param name="openId"></param>
        /// <param name="openIdType"></param>
        /// <returns></returns>
        Task<FLResult<GetMesberResponseDto>> GetMemberAsync(string phoneNumber, string openId, WechatSourceTypeEnum? openIdType);

        /// <summary>
        /// 获取会员获得积分记录列表
        /// 参数四选一必填
        /// </summary>
        /// <param name="memberId"></param>
        /// <param name="openId"></param>
        /// <param name="phoneNumber"></param>
        /// <param name="qrcode"></param>
        /// <returns></returns>
        Task<FLResult<List<GetIncomeRecordResponseDto>>> GetPointsRecordAsync(int? memberId, string openId,string phoneNumber, string qrcode);

        /// <summary>
        /// 获取会员积分记录分页接口    
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<Page<GetIncomeRecordResponseDto>>> GetPointsRecordPageAsync(GetIncomePageRequestDto requestDto);

        /// <summary>
        /// 会员积分扣减
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<FLResult<dynamic>> PointsDeductionAsync(PointsDeductionRequestDto  requestDto);
    }
}
