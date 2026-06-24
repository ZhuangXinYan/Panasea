using Siia.DataCore.DataModel;
using Siia.IRepository;
using Siia.IService;
using Siia.Model.Infrastructure;
using Siia.ModelViews.SearchView;
using Siia.ModelViews.Views;
using Siia.RedisCache;
using Siia.Service.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Siia.Service
{
    public class SAConfigService : BaseService<SAConfig, int>, ISAConfigService
    {
        private readonly ISAConfigRepository _repository;

        public SAConfigService(ISAConfigRepository repository) : base(repository)
        {
            this._repository = repository;
        }


        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<SAConfig>> GetPageListAsync(SAConfigSearch search)
        {
            return await this._repository.GetPageListAsync(search);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<IPagedList<SAConfigView>> GetPageViewListAsync(SAConfigSearch search)
        {
            return await this._repository.GetPageViewListAsync(search);
        }

        /// <summary>
        /// 分页查询
        /// </summary>
        /// <param name="search"></param>
        /// <returns></returns>
        public async Task<SAConfig> GeListAsync(int id)
        {         
            return await this._repository.GetByKeyAsync(id);
        }

        /// <summary>
        /// 编辑
        /// </summary>
        /// <param name="view"></param>
        /// <returns></returns>
        public async Task<RespondView<SAConfigView>> Edit(SAConfigView view)
        {
            var result = new RespondView<SAConfigView>();

            if (view == null)
            {
                result.Message = "参数错误";
                return result;
            }
            if (view.Id <= 0)
            {
                view.CreateTime = DateTime.Now;
                view.IsDelete = false;
                var id = await this._repository.CreateAsync(view);
                result.Status = id > 0;
                view.Id = id;
                result.Data = view;
                result.Message = !(result.Status ?? false) ? "操作失败" : "添加成功";
            }
            else
            {
                view.UpdateTime = DateTime.Now;
                result.Status = await this._repository.UpdateAsync(view);
                result.Message = !(result.Status ?? false) ? "操作失败" : "编辑成功";
                result.Data = view;
            }
            return result;
        }

        public async Task<SAConfig> QueryAsync(string KeyName)
        {
            return await _repository.QueryAsync(KeyName);
        }
    }
}

