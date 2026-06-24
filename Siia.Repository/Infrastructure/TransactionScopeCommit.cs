using Siia.IRepository.Infrastructure;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Siia.Repository.Infrastructure
{
    public class TransactionScopeCommit : ITransactionScopeCommit
    {
        /// <summary>
        /// 提交
        /// </summary>
        /// <param name="action"></param>
        public void Commit(Action action)
        {
            TransactionOptions _option = new TransactionOptions() { Timeout = new TimeSpan(0, 10, 0) };
            _option.IsolationLevel = IsolationLevel.ReadCommitted;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, _option))
            {
                try
                {
                    action?.Invoke();

                    scope.Complete();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }

        /// <summary>
        /// 异步提交
        /// </summary>
        /// <param name="action"></param>
        public async Task CommitAsync(Func<Task> action)
        {
            TransactionOptions _option = new TransactionOptions() { Timeout = new TimeSpan(0, 10, 0) };
            _option.IsolationLevel = IsolationLevel.ReadCommitted;
            using (TransactionScope scope = new TransactionScope(TransactionScopeOption.Required, _option, asyncFlowOption: TransactionScopeAsyncFlowOption.Enabled))
            {
                try
                {
                    await action?.Invoke();
                    scope.Complete();
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
