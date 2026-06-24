using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Siia.IRepository.Infrastructure
{
    public interface ITransactionScopeCommit
    {
        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="action"></param>
        void Commit(Action action);

        /// <summary>
        /// 异步提交
        /// </summary>
        /// <param name="action"></param>
        Task CommitAsync(Func<Task> action);


    }
}
