using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Siia.Utility
{
    public class BulkUtility
    {
        public static IEnumerable<TResult> BatchQuery<T1, TResult>(Func<IEnumerable<T1>, IEnumerable<TResult>> funtion, IEnumerable<T1> inCollection, int maxSupportRowCount = 1000)
        {
            if (funtion == null)
            {
                throw new ArgumentNullException(nameof(funtion));
            }

            var groupCollection = BuildMaxSupportGroupCollection<T1>(inCollection, maxSupportRowCount);

            var collection = new List<TResult>();

            foreach (var item in groupCollection)
            {
                var subCollection = funtion(item);

                if (subCollection!=null&& subCollection.Any())
                {
                    collection.AddRange(subCollection);
                }
            }

            return collection;
        }

        public static IEnumerable<TResult> BatchQuery<T1, T2, TResult>(Func<IEnumerable<T1>, T2, IEnumerable<TResult>> funtion, IEnumerable<T1> inCollection, T2 args2,int maxSupportRowCount = 1000)
        {
            if (funtion == null)
            {
                throw new ArgumentNullException(nameof(funtion));
            }

            var groupCollection = BuildMaxSupportGroupCollection<T1>(inCollection, maxSupportRowCount);

            var collection = new List<TResult>();

            foreach (var item in groupCollection)
            {
                var subCollection = funtion(item, args2);

                if (subCollection != null && subCollection.Any())
                {
                    collection.AddRange(subCollection);
                }
            }

            return collection;
        }


        public static async Task<IEnumerable<TResult>> BatchQueryAsync<T1, TResult>(Func<IEnumerable<T1>, Task<IEnumerable<TResult>>> funtion, IEnumerable<T1> inCollection, int maxSupportRowCount = 1000) {
            if (funtion == null)
            {
                throw new ArgumentNullException(nameof(funtion));
            }

            var groupCollection = BuildMaxSupportGroupCollection<T1>(inCollection, maxSupportRowCount);

            var collection = new List<TResult>();

            foreach (var item in groupCollection)
            {
                var subCollection = await funtion(item);

                if (subCollection != null && subCollection.Any())
                {
                    collection.AddRange(subCollection);
                }
            }
            return collection;
        }

        public static async Task<IEnumerable<TResult>> BatchQueryAsync<T1, T2, TResult>(Func<IEnumerable<T1>, T2, Task<IEnumerable<TResult>>> funtion, IEnumerable<T1> inCollection, T2 args2, int maxSupportRowCount = 1000)
        {
            if (funtion == null)
            {
                throw new ArgumentNullException(nameof(funtion));
            }

            var groupCollection = BuildMaxSupportGroupCollection<T1>(inCollection, maxSupportRowCount);

            var collection = new List<TResult>();

            foreach (var item in groupCollection)
            {
                var subCollection = await funtion(item, args2);

                if (subCollection != null && subCollection.Any())
                {
                    collection.AddRange(subCollection);
                }
            }
            return collection;
        }


        public static void ExecBulkExcute<T>(Func<IEnumerable<T>, bool> bulkExcuteFuction, IEnumerable<T> inCollection, int maxSupportRowCount = 1000)
        {
            if (inCollection == null || inCollection.Count() <= 0)
            {
                // to do whether it is to throw an exception more reasonable
                return;
            }

            if (bulkExcuteFuction == null)
            {
                throw new ArgumentNullException(nameof(bulkExcuteFuction));
            } 

            var groupCollection = BuildMaxSupportGroupCollection<T>(inCollection, maxSupportRowCount); 
            foreach (var subList in groupCollection)
            {
                bulkExcuteFuction(subList);
            }
        }


        public static List<List<T>> BuildMaxSupportGroupCollection<T>(IEnumerable<T> list,int maxSupportRowCount)
        {
            if (list == null || !list.Any())
            {
                throw new ArgumentNullException(nameof(list));
            }

            var groupCollection = new List<List<T>>();

            var totalCount = list.Count();

            if (maxSupportRowCount >= totalCount)
            {
                groupCollection.Add(list.ToList());
            }
            else
            {
                for (int i = 0; i < totalCount; i += maxSupportRowCount)
                {
                    groupCollection.Add(list.Skip(i).Take(maxSupportRowCount).ToList());
                }
            }
            return groupCollection;
        }

      


    }
}
