using Siia.WindowsServices.Extensions.VM.Dto;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.WindowsServices.Extensions.VM
{
    public class LgsApiManager: ILgsApiManager
    {
        private readonly IHttpManager _httpManager;
        private readonly AuthConfig _config;
        private readonly ITokenManager _tokenManager;

        public LgsApiManager(IHttpManager httpManager, AuthConfig config, ITokenManager tokenManager)
        {
            _httpManager = httpManager;
            _config = config;
            _tokenManager = tokenManager;
        }

        /// <summary>
        /// 获取经销商信息
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<ClientResponseDto> GetClientById(long Id)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"Client/GetClientById?id=" + Id;
            return await _httpManager.CallServiceAsync<ClientResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 获取经销商分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<ClientPageResponseDto> GetClientPageAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"Client/GetClientPage?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            return await _httpManager.CallServiceAsync<ClientPageResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 通过编号或名称获取经销商信息
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<GetClientByNameResponse> GetClientByNameAsync(string name, int type)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"Client/GetClientByName?name={name}&type={type}";
            return await _httpManager.CallServiceAsync<GetClientByNameResponse>(url, token?.access_token);
        }

        /// <summary>
        /// 修改经销商
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateClientAsync(UpdateClientRequestDto request, long id)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            var url = _config.lgsApiUri + "Client/UpdateClient?id=" + id;
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, UpdateClientRequestDto>(request, url, token?.access_token, "Put");
        }

        /// <summary>
        /// 添加经销商
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddClientAsync(AddClientRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + "Client/AddClient";
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, AddClientRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 获取产品分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GoodsResponseDto> GetGoodsPageAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"Goods?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            return await _httpManager.CallServiceAsync<GoodsResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 修改产品
        /// </summary>
        /// <param name="request"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateGoodsAsync(UpdateGoodsRequestDto request, long id)
        {
            var url = $"{_config.lgsApiUri}Goods?id={id}";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, UpdateGoodsRequestDto>(request, url, token?.access_token, "Put");
        }

        /// <summary>
        /// 添加产品
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddGoodsAsync(GoodsRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + "Goods";
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, GoodsRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 计量单位分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<UnitResponseDto> GetUnitPageAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"PackUtil?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            return await _httpManager.CallServiceAsync<UnitResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 修改计量单位
        /// </summary>
        /// <param name="id"></param>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateUnitAsync(long id, UpdateUnitRequestDto entity)
        {
            var url = $"{_config.lgsApiUri}PackUtil?id={id}";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto,UpdateUnitRequestDto>(entity, url, token?.access_token, "Put");
        }

        /// <summary>
        /// 添加计量单位
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddUnitAsync(UpdateUnitRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}PackUtil";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, UpdateUnitRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 仓库分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<DepotResponseDto> GetDepotPageAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"Depot?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"), false);
            return await _httpManager.CallServiceAsync<DepotResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 修改仓库
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateDepotAsync(long id, UpdateDepotRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}Depot?id={id}";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, UpdateDepotRequestDto>(requestDto, url, token?.access_token, "Put");
        }

        /// <summary>
        /// 添加仓库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddDepotAsync(UpdateDepotRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}Depot";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, UpdateDepotRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 添加入库单
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddInStoreOrder(AddInStoreOrderRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}InStoreOrder";
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, AddInStoreOrderRequestDto>(requestDto, url, token?.access_token);
        }
        
        /// <summary>
        /// 修改入库单
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateInStoreOrder(long id, AddInStoreOrderRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}InStoreOrder?id={id}";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, AddInStoreOrderRequestDto>(requestDto, url, token?.access_token, "Put");
        }

        /// <summary>
        /// 入库单
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InStoreOrderResponseDto> GetInStoreOrderPageAsync(PageRequest request)
        {
            var url = $"{_config.lgsApiUri}InStoreOrder?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<InStoreOrderResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 入库明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<InStoreOrderDetailResponseDto> GetInStoreOrderDetailPageAsync(PageRequest request)
        {
            var url = $"{_config.lgsApiUri}InStoreOrderDetail?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<InStoreOrderDetailResponseDto>(url, token?.access_token);
        }


        /// <summary>
        /// 添加出库单
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddOutStoreOrder(AddOutStoreOrderRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}OutStoreOrder/AddOutStoreOrder";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, AddOutStoreOrderRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 修改出库单
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateOutStoreOrder(UpdateOutStoreOrderRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}OutStoreOrder/UpdateOutStoreOrder";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, UpdateOutStoreOrderRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 出库明细
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OutStoreDetailsResponseDto> GetOutStoreDetailsPageAsync(PageRequest request)
        {
            var url = $"{_config.lgsApiUri}OutStoreDetails?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            return await _httpManager.CallServiceAsync<OutStoreDetailsResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 获取防伪码基本信息
        /// </summary>
        /// <param name="code"></param>
        /// <param name="isNeedClientArea"></param>
        /// <returns></returns>
        public async Task<AntiFakeCodeResponseDto> GetAntiFakeCodeInfoAsync(string code, bool isNeedClientArea)
        {
            var url = $"{_config.lgsApiUri}AntiFakeCode/GetAntiFakeCodeInfo?code={code}&isNeedClientArea={isNeedClientArea}";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<AntiFakeCodeResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 入库单入库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> PutDepotByInStoreOrderAsync(PutDepotByInStoreOrderRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}InStoreOrder/PutDepotByInStoreOrder";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, PutDepotByInStoreOrderRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 直接入库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> PutDepotDirectAsync(PutDepotByInStoreOrderRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}InStoreOrder/PutDepotDirect";
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, PutDepotByInStoreOrderRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 出库单出库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> StoreOrderOutAsync(StoreOrderOutRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}OutStoreOrder/StoreOrderOut";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, StoreOrderOutRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 直接出库
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> StoreOutAsync(StoreOutRequestDto requestDto)
        {
            var url = $"{_config.lgsApiUri}OutStoreOrder/StoreOut";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, StoreOutRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 装箱
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> PackingBoxAsync(PackingBoxRequestDto requestDto)
        {
            if (string.IsNullOrEmpty(requestDto.clientId))
                requestDto.clientId = _config.client_id;
            if(string.IsNullOrEmpty(requestDto.customerCode))
                requestDto.customerCode = _config.customerCode;
            var url = $"{_config.lgsApiUri}InStoreOrder/PackingBox";
            var token = await _tokenManager.GetCacheClientTokenAsync();
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, PackingBoxRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 产品类别分页
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GoodsClasssResponseDto> GetGoodsClassPageAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + $"GoodsClass?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"), false);
            return await _httpManager.CallServiceAsync<GoodsClasssResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 新增产品
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> AddGoodsClassAsync(GoodsClassRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + "GoodsClass";
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, GoodsClassRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 修改产品
        /// </summary>
        /// <param name="id"></param>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> UpdateGoodsClassAsync(long id, GoodsClassRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + "GoodsClass?id=" + id;
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, GoodsClassRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 不入库关联产品
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> BindGoodsAsync(BindGoodsRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.bindGoodsApiUri + "BindGoods/LogisticsBindGoods";
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, BindGoodsRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 获取出库单分页列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<OutStoreOrderPageResponse> GetOutStoreOrderAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            var url = _config.lgsApiUri + $"OutStoreOrder?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            return await _httpManager.CallServiceAsync<OutStoreOrderPageResponse>(url, token?.access_token);
        }

        /// <summary>
        /// 替换
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> ReplaceBoxAsync(List<ReplaceBox> replaces)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            var url = _config.lgsApiUri + "InStoreOrder/ReplaceBox";
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, List<ReplaceBox>>(replaces, url, token?.access_token);
        }

        /// <summary>
        /// 经销商数据源
        /// </summary>
        /// <returns></returns>
        public async Task<ClientDataSourceResponseDto> GetClientDataSourceAsync()
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + "Client/GetDataSource";
            return await _httpManager.CallServiceAsync<ClientDataSourceResponseDto>(url, token?.access_token);
        }

        /// <summary>
        /// 扩展文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public async Task<UploadExtendFileResponseDto> UploadExtendFileAsync(string filePath)
        {
            var token = await _tokenManager.GetCacheClientTokenAsync();
            var url = _config.lgsApiUri + "Common/UploadExtendFile";
            return _httpManager.FormDataFile<UploadExtendFileResponseDto>("file", filePath, null, url, token?.access_token);
        }

        /// <summary>
        /// 删除经销商
        /// </summary>
        /// <param name="Id"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> DeleteClientAsync(long Id)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            var url = _config.lgsApiUri + $"Client/DeleteClient?clientId={Id}";
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto>(url, token?.access_token, "delete");
        }

        /// <summary>
        /// 经销商出库详情
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<ClientOutStoreOrderDetailResponse> ClientOutStoreOrderDetailAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            var url = _config.lgsApiUri + $"ClientOutStoreOrderDetail?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
                }, Encoding.GetEncoding("utf-8"));
            url += "&Type=1";
            return await _httpManager.CallServiceAsync<ClientOutStoreOrderDetailResponse>(url, token?.access_token);
        }

        /// <summary>
        /// 门店积分
        /// </summary>
        /// <param name="requestDto"></param>
        /// <returns></returns>
        public async Task<LgsBaseResponseDto> SaveStoreIntegralAsync(SaveStoreIntegralRequestDto requestDto)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();           
            var url = _config.lgsApiUri + $"Store/SaveStoreIntegral";
            if (!requestDto.userId.HasValue) 
            {
                var user = await _tokenManager.GetUserInfoAsync(token?.access_token);
                requestDto.userId = int.Parse(user.sub);
            }          
            return await _httpManager.CallServiceAsync<LgsBaseResponseDto, SaveStoreIntegralRequestDto>(requestDto, url, token?.access_token);
        }

        /// <summary>
        /// 门店分页查询
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<StoreResponseDto> GetStorePageAsync(PageRequest request)
        {
            var token = await _tokenManager.GetCacheUPDTokenAsync();
            var url = _config.lgsApiUri + $"Store/GetStorePage?" + QueryStringHelper.BuildQuery(new Dictionary<string, string>() 
            {
                    { "page", request.page.ToString() },
                    { "pageSize", request.pageSize.ToString() },
                    { "advanceQuery", JsonConvert.SerializeObject(request.advanceQuery) }
            }, Encoding.GetEncoding("utf-8"));
            return await _httpManager.CallServiceAsync<StoreResponseDto>(url, token?.access_token);
        }
    }
}
