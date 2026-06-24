using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Siia.Model.Infrastructure
{
    /// <summary>
    /// 分页数据
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class PageList<T> : IPagedList<T>
    {
        /// <summary>
        /// 当前
        /// </summary>
        public int PageIndex { get; private set; }

        /// <summary>
        /// 页容量
        /// </summary>
        public int PageSize { get; private set; }

        /// <summary>
        /// 总数
        /// </summary>
        public int TotalCount { get; private set; }

        /// <summary>
        /// 总页数
        /// </summary>
        public int TotalPages { get; private set; }

        /// <summary>
        /// 是否有前页
        /// </summary>
        public bool HasPreviousPage
        {
            get { return (PageIndex > 0); }
        }

        /// <summary>
        /// 是否有后一页
        /// </summary>
        public bool HasNextPage
        {
            get { return (PageIndex + 1 < TotalPages); }
        }

        /// <summary>
        /// 数据
        /// </summary>
        public IEnumerable<T> Data { get; private set; }

        /// <summary>
        /// Ctor
        /// </summary>
        /// <param name="source">source</param>
        /// <param name="offset">Page index</param>
        /// <param name="limit">Page size</param>
        /// <param name="totalCount">Total count</param>
        public PageList(IEnumerable<T> source, int _totalCount, BaseSearch searchBaseModel)
        {
            if (searchBaseModel.pageSize <= 0)
            {
                searchBaseModel.pageSize = 10;
            }
            TotalCount = _totalCount;
            TotalPages = TotalCount / searchBaseModel.pageSize;

            if (TotalCount % searchBaseModel.pageSize > 0)
                TotalPages++;

            this.PageSize = searchBaseModel.pageSize;
            this.PageIndex = searchBaseModel.pageNo;
            this.Data = source;
        }

    }


    /// <summary>
    /// Paged list interface
    /// </summary>
    public interface IPagedList<T>
    {
        /// <summary>
        /// 当前页
        /// </summary>
        int PageIndex { get; }

        /// <summary>
        /// 页容量
        /// </summary>
        int PageSize { get; }

        /// <summary>
        /// 总数量
        /// </summary>
        int TotalCount { get; }

        /// <summary>
        /// 总数
        /// </summary>
        int TotalPages { get; }

        /// <summary>
        /// 是否存在前一页
        /// </summary>
        bool HasPreviousPage { get; }

        /// <summary>
        /// 是否存在后一页
        /// </summary>
        bool HasNextPage { get; }

        /// <summary>
        /// 数据
        /// </summary>
        IEnumerable<T> Data { get; }
    }
}
