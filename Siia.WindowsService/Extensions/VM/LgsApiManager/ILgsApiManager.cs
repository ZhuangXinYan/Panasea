using System.Threading.Tasks;
using System.Collections.Generic;
using Siia.WindowsServices.Extensions.VM.Dto;
using System.Collections.Specialized;
using System.IO;
using System.Text;

namespace Siia.WindowsServices.Extensions.VM
{
    public interface ILgsApiManager
    {
        #region 产品类别
        /// <summary>
        /// 产品类别分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GoodsClasssResponseDto> GetGoodsClassPageAsync(PageRequest request);
        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddGoodsClassAsync(GoodsClassRequestDto requestDto);
        /// <summary>
        /// 修改
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateGoodsClassAsync(long id, GoodsClassRequestDto requestDto);

        #endregion

        #region 产品
        /// <summary>
        /// 产品分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<GoodsResponseDto> GetGoodsPageAsync(PageRequest request);

        /// <summary>
        /// 添加产品
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddGoodsAsync(GoodsRequestDto requestDto);

        /// <summary>
        /// 修改产品
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateGoodsAsync(UpdateGoodsRequestDto requestDto, long id); 
        #endregion

        #region 经销商
        /// <summary>
        /// 经销商分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<ClientPageResponseDto> GetClientPageAsync(PageRequest request);

        /// <summary>
        /// 获取经销商信息
        /// </summary>
        /// <param name="Id">经销商Id</param>
        /// <returns></returns>
        Task<ClientResponseDto> GetClientById(long Id);

        /// <summary>
        /// 通过编号或名称获取经销商信息
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type">1(根据code模糊查询)，2(根据名称模糊查询)</param>
        /// <returns></returns>
        Task<GetClientByNameResponse> GetClientByNameAsync(string name, int type);

        /// <summary>
        /// 添加经销商
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddClientAsync(AddClientRequestDto requestDto);

        /// <summary>
        /// 修改经销商
        /// </summary>
        /// <param name="requestDto"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateClientAsync(UpdateClientRequestDto requestDto, long id);

        /// <summary>
        /// 获取经销商数据源（key-value）
        /// </summary>
        /// <returns></returns>
        Task<ClientDataSourceResponseDto> GetClientDataSourceAsync();
        
        /// <summary>
        /// 删除经销商
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> DeleteClientAsync(long Id);
        #endregion

        #region 经销商出库
        /// <summary>
        /// 经销商出库详情
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<ClientOutStoreOrderDetailResponse> ClientOutStoreOrderDetailAsync(PageRequest request);
        #endregion

        #region 计量单位
        /// <summary>
        /// 计量单位分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<UnitResponseDto> GetUnitPageAsync(PageRequest request);

        /// <summary>
        /// 修改计量单位
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateUnitAsync(long id, UpdateUnitRequestDto requestDto);

        /// <summary>
        /// 添加计量单位
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddUnitAsync(UpdateUnitRequestDto requestDto); 
        #endregion

        #region 仓库
        /// <summary>
        /// 仓库分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<DepotResponseDto> GetDepotPageAsync(PageRequest request);

        /// <summary>
        /// 修改仓库
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateDepotAsync(long id, UpdateDepotRequestDto requestDto);

        /// <summary>
        /// 添加仓库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddDepotAsync(UpdateDepotRequestDto requestDto);

        #endregion

        #region 入库单
        /// <summary>
        /// 入库单分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<InStoreOrderResponseDto> GetInStoreOrderPageAsync(PageRequest request);
        /// <summary>
        /// 入库明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<InStoreOrderDetailResponseDto> GetInStoreOrderDetailPageAsync(PageRequest request);

        /// <summary>
        /// 添加入库单
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddInStoreOrder(AddInStoreOrderRequestDto requestDto);

        /// <summary>
        /// 修改入库单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateInStoreOrder(long id, AddInStoreOrderRequestDto requestDto);
        #endregion

        # region 入库

        /// <summary>
        /// 装箱
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> PackingBoxAsync(PackingBoxRequestDto requestDto);

        /// <summary>
        /// 入库单入库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> PutDepotByInStoreOrderAsync(PutDepotByInStoreOrderRequestDto requestDto);

        /// <summary>
        /// 直接入库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> PutDepotDirectAsync(PutDepotByInStoreOrderRequestDto requestDto);
        #endregion

        #region 出库单

        /// <summary>
        /// 出库单分页查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<OutStoreOrderPageResponse> GetOutStoreOrderAsync(PageRequest request);

        /// <summary>
        /// 出库明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<OutStoreDetailsResponseDto> GetOutStoreDetailsPageAsync(PageRequest request);

        /// <summary>
        /// 添加出库单
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> AddOutStoreOrder(AddOutStoreOrderRequestDto requestDto);

        /// <summary>
        /// 修改出库单
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> UpdateOutStoreOrder(UpdateOutStoreOrderRequestDto requestDto);
        #endregion

        #region 出库
        /// <summary>
        /// 出库单出库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> StoreOrderOutAsync(StoreOrderOutRequestDto requestDto);

        /// <summary>
        /// 直接出库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> StoreOutAsync(StoreOutRequestDto requestDto);
        #endregion

        #region 防伪查询

        Task<AntiFakeCodeResponseDto> GetAntiFakeCodeInfoAsync(string code, bool isNeedClientArea);
        #endregion

        #region 绑定产品
        /// <summary>
        /// 绑定产品
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> BindGoodsAsync(BindGoodsRequestDto requestDto);
        #endregion

        #region 产品替换
        Task<LgsBaseResponseDto> ReplaceBoxAsync(List<ReplaceBox> replaces);
        #endregion

        #region 门店
        /// <summary>
        /// 门店积分
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        Task<LgsBaseResponseDto> SaveStoreIntegralAsync(SaveStoreIntegralRequestDto requestDto);

        /// <summary>
        /// 门店分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        Task<StoreResponseDto> GetStorePageAsync(PageRequest request);


        #endregion

        #region Common
        /// <summary>
        /// 上传扩展文件
        /// </summary>
        /// <returns></returns>
        Task<UploadExtendFileResponseDto> UploadExtendFileAsync(string filePath);
        #endregion
    }
}
