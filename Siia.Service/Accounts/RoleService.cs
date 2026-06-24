using Siia.Common;
using Siia.DataCore.DataModel;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository;
using Siia.IService;
using Siia.Model;
using Siia.Model.Infrastructure;
using Siia.Service.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Transactions;

namespace Siia.Service
{
    public class RoleService : IRoleService
    {
        #region 构造
        private readonly IRoleRepository roleRepository;
        private readonly IRoleMenuMapRepository roleMenuMapRepository;

        public RoleService(
            IRoleRepository _roleRepository,
            IRoleMenuMapRepository roleMenuMapRepository
            )
        {
            this.roleRepository = _roleRepository;
            this.roleMenuMapRepository = roleMenuMapRepository;
        }
        #endregion

        public int AddRole(RoleView view)
        {
            return this.roleRepository.Create(view);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<RoleView>> GetRoleViewList(RoleSearch search)
        {
            return await this.roleRepository.GetRoleViewList(search);
        }

        /// <summary>
        /// 编辑角色
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        public async Task<RespondInfo> EditRole(RoleView view)
        {
            var result = new RespondInfo();
            if (view == null)
            {
                result.Message = "参数错误";
                return result;
            }

            var _view = await this.roleRepository.GetByKeyAsync(view.Id);

            if (_view == null && view.Id > 0)
            {
                result.Message = "数据不存在";
                return result;
            }

            if (view.Id > 0)
            {
                result.Status = await this.roleRepository.UpdateAsync(view);
            }
            else
            {
                view.CreateTime = DateTime.Now;
                view.CreateUserId = 1;
                view.Disabled = false;

                result.Status = await this.roleRepository.CreateAsync(view) > 0;
            }

            result.Message = (result.Status ?? false) ? "操作成功" : "操作失败";

            return result;
        }

        /// <summary>
        /// 删除角色
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<bool> DeleteAsync(int id)
        {
            return await this.roleRepository.DeleteByKeyAsync(id) > 0;
        }

        /// <summary>
        /// 获取角色
        /// </summary>
        /// <returns></returns>
        public async Task<IEnumerable<IntOptionView>> GetRoleList()
        {
            var all = (await this.roleRepository.GetAllAsync() ?? new List<Roles>());
            return all.Select(p => new IntOptionView { value = p.Id, text = p.RoleName });
        }

        /// <summary>
        /// 禁用角色
        /// </summary>
        /// <param name="IdList"></param>
        /// <param name="status"></param>
        /// <returns></returns>
        public async Task<RespondInfo> DisabledRole(IEnumerable<int> IdList, bool status)
        {
            if (IdList == null || !IdList.Any())
            {
                return new RespondInfo(false, "参数错误");
            }

            var _status = await this.roleRepository.DisabledRole(IdList, status);

            return new RespondInfo(_status, (_status ?? false) ? "操作成功" : "操作失败");
        }


        public  async  Task<Roles> GetRole(int id)
        {
            return await this.roleRepository.GetByKeyAsync(id);
        }


        /// <summary>
        /// 设置角色权限
        /// </summary>
        /// <param name="menuList"></param>
        /// <param name="roleid"></param>
        /// <returns></returns>
        public async Task<RespondInfo> SetRoleRight(IEnumerable<int> menuList, int roleid)
        {
            var result = new RespondInfo(false);

            var _inDBList = await this.roleMenuMapRepository.GetMemuByRoleId(roleid);

            //删除
            var _deleteList = _inDBList.Where(p => !menuList.Contains(p.MenuId ?? 0));

            //添加
            var addMenuList = menuList.Where(p => !_inDBList.Select(p => p.MenuId).Contains(p));

            var status = false;

            TransactionOptions option = new TransactionOptions() { Timeout = new TimeSpan(0, 10, 0) };
            option.IsolationLevel = IsolationLevel.ReadCommitted;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, option))
            {
                try
                {
                    if (_deleteList.Any())
                    {
                        foreach (var item in _deleteList)
                        {
                            this.roleMenuMapRepository.DeleteByKey(item.Id);
                        }
                    }

                    if (addMenuList.Any())
                    {
                        this.roleMenuMapRepository.Create(addMenuList.Select(p => new DataCore.Account.RoleMenuMap
                        {
                            MenuId = p,
                            RoleId = roleid,
                            CreateTime = DateTime.Now,
                            CreateUserId = 1,
                        }));
                    }

                    scope.Complete();
                    status = true;
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw ex;
                }
            }
            result.Status = status;
            result.Message = (status ? "操作成功" : "操作失败");

            return result;
        }
    }
}
