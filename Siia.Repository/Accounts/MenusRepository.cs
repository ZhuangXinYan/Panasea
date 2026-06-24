using Siia.Common;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository;
using Siia.Model;
using Siia.Repository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;

namespace Siia.Repository
{
    /// <summary>
    /// 菜单目录
    /// </summary>
    public class MenusRepository : BaseRepository<Menus, int>, IMenusRepository
    {

        /// <summary>
        /// 获取一级菜单
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntOptionView>> GetRootMenu()
        {
            var sql = $" select id as value ,TreeText as text from {base.TableName} where ParentId = 0; ";
            return await base.QueryAsync<IntOptionView>(sql);
        }


        /// <summary>
        /// 获取菜单
        /// </summary>
        /// <returns></returns>
        public async Task<MenusTreeView> GetMenu(int id)
        {
            var sql = $" select * from  menus where id=@id";         
            return await base.QueryFirstOrDefaultAsync<MenusTreeView>(sql,new {id });
        }



        /// <summary>
        /// 获取个人菜单
        /// </summary>
        /// <param name="userid"></param>
        /// <returns></returns>
        public async Task<IEnumerable<Menus>> GetMenuListByUserId(int userid)
        {
            var sql = @"select * from menus 
                        where Enabled = 1 and Id in (select id from (select menu.Id 
					    from AccountsRoleMap map
                        inner join Roles roles
                        on map.RoleId = roles.Id 
                        and roles.IsDelete <> 1
                        and AccountsId = @userid
                        inner join RoleMenuMap menumap
                        on  roles.Id = menumap.RoleId
                        inner join menus menu
                        on menumap.MenuId = menu.id) t)
                        union 
                        select * from menus 
                        where Enabled = 1 and id in (select ParentID from menus where Id in (
                        select id from  (select menu.Id 
					    from AccountsRoleMap map
                        inner join Roles roles
                        on map.RoleId = roles.Id 
                        and roles.IsDelete <> 1
                        and AccountsId =  @userid
                        inner join RoleMenuMap menumap
                        on  roles.Id = menumap.RoleId
                        inner join menus menu
                        on menumap.MenuId = menu.id) t))
                        union 
                        select * from menus 
                        where Enabled = 1 and 
                        id in (select ParentID from menus 
                        where id in (select ParentID from menus where Id in (select id from  (select menu.Id 
						from AccountsRoleMap map
                        inner join Roles roles
                        on map.RoleId = roles.Id 
                        and roles.IsDelete <> 1
                        and AccountsId =  @userid
                        inner join RoleMenuMap menumap
                        on  roles.Id = menumap.RoleId
                        inner join menus menu
                        on menumap.MenuId = menu.id) t)));";

            return await base.QueryAsync<Menus>(sql, new { userid });
        }
    }
}
