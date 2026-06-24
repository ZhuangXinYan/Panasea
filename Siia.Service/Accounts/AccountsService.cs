using Siia.Common;
using Siia.DataCore;
using Siia.DataCore.Account;
using Siia.DataCore.DataModel.Account;
using Siia.IRepository;
using Siia.IService;
using Siia.Model;
using Siia.Model.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Siia.Service
{
    public class AccountsService : IAccountsService
    {
        #region 构造函数

        private readonly IAccountsRepository repository;
        private readonly IAccountsRoleMapRepository accountsRoleMapRepository;
        private readonly IRoleRepository roleRepository;

        public AccountsService(
            IAccountsRepository repository,
            IAccountsRoleMapRepository accountsRoleMapRepository,
            IRoleRepository roleRepository

            )
        {
            this.repository = repository;
            this.accountsRoleMapRepository = accountsRoleMapRepository;
            this.roleRepository = roleRepository;
        }

        #endregion

        /// <summary>
        /// 用户查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<AccountsView>> GetAccountsView(AccountsSearch search)
        {
            return await this.repository.GetAccountsView(search);
        }


        /// <summary>
        /// 根据用户Id查询
        /// </summary>
        /// <param name="username"></param>
        /// <returns></returns>
        public async Task<QueryAccountsView> GetById(int Id)
        {
            var _account = await this.repository.GetById(Id);
            var _roleList = new List<int>();
            if (_account != null)
            {
                var _roleId = (await this.accountsRoleMapRepository.GetAccountsRoleId(_account.Id) ?? new List<int>());
                _roleList = ((List<int>)(await this.roleRepository.GetListById(_roleId) ?? new List<int>()));
            }
            var _view = _account.MapTo<QueryAccountsView>();
            if (_view != null)
            {
                _view.RoleIdList = _roleList;
            }

            return _view;
        }

        /// <summary>
        /// 编辑用户
        /// </summary>
        /// <param name="view"></param>
        /// <param name="Userid"></param>
        /// <returns></returns>
        public async Task<RespondInfo> EditAccounts(EditAccountsView view, int Userid)
        {
            var result = new RespondInfo(false);

            if (view == null)
            {
                result.Message = "参数错误";
                return result;
            }
            else if (view.RoleIdList == null || !view.RoleIdList.Any())
            {
                result.Message = "请选择角色";
                return result;
            }

            var _view = await this.repository.GetByKeyAsync(view.Id);
            if (view.Id > 0 && _view == null)
            {
                result.Message = "数据不存在";
                return result;
            }

            var _list = await this.repository.GetByUserName(view.UserName);

            if (_list != null && _list.Any(p => p.Id != view.Id))
            {
                result.Message = "用户名已存在";
                return result;
            }

            //密码
            if (!string.IsNullOrEmpty(view.PasswordStr))
            {
                view.Password = Siia.Common.Encrypt.EncryptPassword(view.PasswordStr);
            }
            else if (view.Id > 0 && view.PasswordStr == null)
            {
                view.Password = _view.Password;
            }
            else if (view.Id <= 0 && view.PasswordStr == null)
            {
                view.Password =  Siia.Common.Encrypt.EncryptPassword(WebConfig.DefaultPassword);
            }

            //原有关联
            var _mapList = (await this.accountsRoleMapRepository.GetAccountsRoleMap(view.Id) ?? new List<AccountsRoleMap>());

            TransactionOptions option = new TransactionOptions() { Timeout = new TimeSpan(0, 10, 0) };
            option.IsolationLevel = IsolationLevel.ReadCommitted;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, option))
            {
                try
                {
                    #region 用户部分
                    if (view.Id > 0)
                    {
                        view.UpdateTime = DateTime.Now;
                        view.UpdateUserId = Userid;
                        result.Status = this.repository.Update(view);
                    }
                    else
                    {
                        view.CreateTime = DateTime.Now;
                        view.CreateUserId = Userid;
                        view.ErrorTimes = 0;
                        view.Id = this.repository.Create(view);
                    }
                    #endregion

                    #region 角色关联部分

                    //删除
                    var idlist = _mapList.Where(p => !(view.RoleIdList ?? new List<int>()).Contains(p.RoleId ?? 0)).Select(p => p.Id);

                    if (idlist != null && idlist.Any())
                    {
                        this.accountsRoleMapRepository.DeleteByIdList(idlist);
                    }

                    var _addList = (view.RoleIdList ?? new List<int>()).Where(p => !_mapList.Select(r => r.RoleId).Contains(p)).Select(p => new AccountsRoleMap
                    {
                        AccountsId = view.Id,
                        RoleId = p,
                        CreateTime = DateTime.Now,
                        CreateUserId = Userid
                    });

                    this.accountsRoleMapRepository.Create(_addList);

                    //添加


                    #endregion

                    scope.Complete();
                    result.Status = true;
                    result.Message = "操作成功";
                }
                catch (Exception ex)
                {
                    scope.Dispose();
                    throw ex;
                }
            }
            return result;
        }

        /// <summary>
        /// 批量禁用启用
        /// </summary>
        /// <param name="IdLsit"></param>
        /// <param name="status">true 禁用 </param>
        /// <returns></returns>
        public async Task<RespondInfo> ChangeStatus(IEnumerable<int> IdLsit, bool status, int Userid)
        {
            var result = new RespondInfo(false);

            result.Status = await this.repository.ChangeStatus(IdLsit, status, Userid);

            result.Message = (result.Status ?? false) ? "操作成功" : "操作失败";

            return result;
        }

        public async Task<bool> DeleteByKeyAsync(int id, int operater)
        {
            var user = await repository.GetByKeyAsync(id);
            if (user == null) return false;
            user.IsDelete = true;
            user.Disabled = true;
            user.UpdateTime = DateTime.Now;
            user.UpdateUserId = operater;
            return await repository.UpdateAsync(user);
        }

        public async Task<bool> ChangePasswordAsync(int id, string pwd)
        {
            var user = await repository.GetByKeyAsync(id);
            if (user == null) return false;
            user.Password = Siia.Common.Encrypt.EncryptPassword(pwd);
            user.UpdateTime = DateTime.Now;
            user.UpdateUserId = id;
            return await repository.UpdateAsync(user);
        }



        /// <summary>
        /// 登陆
        /// </summary>
        /// <param name="UserName"></param>
        /// <param name="Password"></param>
        /// <returns></returns>
        public async Task<RespondView<LoginAccountsView>> UserLogin(string UserName, string Password)
        {
            var result = new RespondView<LoginAccountsView>(false);
            if (string.IsNullOrEmpty(UserName) || string.IsNullOrEmpty(Password))
            {
                result.Message = "请填写用户名或密码";
                return result;
            }
            var password = Siia.Common.Encrypt.EncryptPassword(Password);
            var _list = await this.repository.GetAccountsViewByName(UserName);
            if (_list == null || !_list.Any())
            {
                result.Message = "用户名不存在";
                return result;
            }
            var _first = _list.First();
            if (_first.ErrorTimes >= 3)
            {
                result.Message = "账号已锁定";
                return result;
            }
            if (_first.Disabled ?? false)
            {
                result.Message = "账号已禁用";
                return result;
            }
            if (!_first.Password.SequenceEqual(password))
            {
                result.Message = "密码错误";
                var times = _first.ErrorTimes += 1;
                if (times >=3) _first.Disabled = true;                
                await repository.EditErrorTimesAsync(_first.Id, times);
                return result;
            }
            await repository.EditErrorTimesAsync(_first.Id, 0);
            _first.Password = null;
            _first.AccountsRoleList = await this.roleRepository.GetListByIDList(_first.RoleIdList);
            result.Data = _first;
            result.Status = true;
            result.Message = "登录成功";
            return result;
        }
    }
}
