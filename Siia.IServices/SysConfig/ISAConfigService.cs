using Siia.DataCore.DataModel;
using Siia.IService.Infrastructure;
using Siia.Model.Infrastructure;
using Siia.ModelViews.SearchView;
using Siia.ModelViews.Views;
using System.Threading.Tasks;

namespace Siia.IService
{
    public interface ISAConfigService : IBaseService<SAConfig, int>
    {
        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<SAConfig>> GetPageListAsync(SAConfigSearch search);

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        Task<IPagedList<SAConfigView>> GetPageViewListAsync(SAConfigSearch search);

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        Task<RespondView<SAConfigView>> Edit(SAConfigView view);

        Task<SAConfig> QueryAsync(string KeyName);

        Task<SAConfig> GeListAsync(int id);
    }
}
