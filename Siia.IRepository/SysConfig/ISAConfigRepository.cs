using Siia.DataCore.DataModel;
using Siia.IRepository.Infrastructure;
using Siia.Model.Infrastructure;
using Siia.ModelViews.SearchView;
using Siia.ModelViews.Views;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    public interface ISAConfigRepository : IBaseRepository<SAConfig, int>
    {
        #region 分页

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<SAConfig>> GetPageListAsync(SAConfigSearch search);

        /// <summary>
        /// 分页查询，需组织SQL
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<SAConfigView>> GetPageViewListAsync(SAConfigSearch search);

        #endregion

        Task<SAConfig> QueryAsync(string KeyName);
    }
}
