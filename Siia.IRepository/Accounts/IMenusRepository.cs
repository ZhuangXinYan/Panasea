using Siia.Common;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository.Infrastructure;
using Siia.Model;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Siia.IRepository
{
    /// <summary>
    /// 菜单目录
    /// </summary>
    public interface IMenusRepository : IBaseRepository<Menus, int>
    {

        /// <summary>
        /// 获取一级菜单
        /// </summary>
        /// <returns></returns>
        Task<IEnumerable<IntOptionView>> GetRootMenu();

        /// <summary>
        /// 获取个人菜单
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        Task<IEnumerable<Menus>> GetMenuListByUserId(int userid);


        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <returns></returns>
        Task<MenusTreeView> GetMenu(int id);

    }
}
