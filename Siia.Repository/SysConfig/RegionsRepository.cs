using Siia.DataCore.BasicData;
using Siia.IRepository;
using Siia.Repository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.Repository
{
    public class RegionsRepository : BaseRepository<Regions, int>, IRegionsRepository
    {
        /// <summary>
        /// 获取省份信息
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<Regions>> GetProvinceCodeList()
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} where  parentid = 0; ";

            return await base.QueryAsync<Regions>(sql);
        }

        /// <summary>
        /// 获取数据，层级深度
        /// </summary>
        /// <param name="Depth"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Regions>> GetRegionByDepth(int? Depth)
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} where  1 = 1 ";

            if (Depth.HasValue)
            {
                sql += " and Depth <= @Depth ";
            }
            return await base.QueryAsync<Regions>(sql, new { Depth });
        }

        /// <summary>
        /// 使用编号获取信息
        /// </summary>
        /// <param name="RegionIDList"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Regions>> GetByIdList(IEnumerable<int?> RegionIDList)
        {
            string sql = $" select { string.Join(",", this.ColumnNameDic.Select(p => $" {p.Value} as {p.Key} ")) } from {this.TableName} where  regionid in @RegionIDList; ";

            return await base.QueryAsync<Regions>(sql, new { RegionIDList });
        }

        /// <summary>
        /// 使用城市编号，获取层级路径
        /// </summary>
        /// <param name="code"></param>
        /// <returns></returns>
        public async Task<string> GetRegionPath(string code)
        {
            var sql = @"select 
                        (case pr.RegionId when null then '' else CONVERT( nvarchar(20),pr.RegionId) + ',' end) +
                        (case city.RegionId when null then '' else CONVERT( nvarchar(20),city.RegionId) + ',' end) +
                        (case area.RegionId when null then '' else CONVERT( nvarchar(20),area.RegionId)  end) as Path
                        from Regions area
                        left join Regions city
                        on area.ParentId = city.RegionId
                        left join Regions pr
                        on city.ParentId = pr.RegionId
                        where area.Code = @code ";

            return await base.QueryFirstOrDefaultAsync<string>(sql, new { code });
        }

        /// <summary>
        /// 使用城市名称模糊匹配
        /// </summary>
        /// <param name="cityName"></param>
        /// <returns></returns>
        public async Task<string> GetRegionByName(string cityName)
        {
            var sql = @"select 
                        (case pr.RegionId when null then '' else CONVERT( nvarchar(20),pr.RegionId) + ',' end) +
                        (case city.RegionId when null then '' else CONVERT( nvarchar(20),city.RegionId)  end) as Path
                        from  Regions city
                        left join Regions pr
                        on city.ParentId = pr.RegionId
                        where city.RegionName like @cityName and city.Depth = 2 ";

            return await base.QueryFirstOrDefaultAsync<string>(sql, new { cityName = $"%{cityName}%" });
        }
    }
}
