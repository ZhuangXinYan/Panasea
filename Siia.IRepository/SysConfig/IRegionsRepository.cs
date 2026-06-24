using Siia.DataCore.BasicData;
using Siia.IRepository.Infrastructure;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    public interface IRegionsRepository : IBaseRepository<Regions, int>
    {
        /// <summary>
        /// 获取省份信息
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<Regions>> GetProvinceCodeList();

        /// <summary>
        /// 获取数据，层级深度
        /// </summary>
        /// <param name="Depth"></param>
        /// <returns></returns>
        Task<IEnumerable<Regions>> GetRegionByDepth(int? Depth);

        /// <summary>
        /// 使用编号获取信息
        /// </summary>
        /// <param name="RegionIDList"></param>
        /// <returns></returns>
        Task<IEnumerable<Regions>> GetByIdList(IEnumerable<int?> RegionIDList);

        /// <summary>
        /// 使用城市编号，获取层级路径
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        Task<string> GetRegionPath(string code);

        /// <summary>
        /// 使用城市名称模糊匹配
        /// </summary>
        /// <param name="cityName"></param>
        /// <returns></returns>
        Task<string> GetRegionByName(string cityName);
    }
}
