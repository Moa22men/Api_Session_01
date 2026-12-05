using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction.Common
{
    public class PaginatedResult<TResult>
    {
        public PaginatedResult(int pageIndex, int pageSize, int totalCount, IEnumerable<TResult> data)
        {
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = totalCount;
            Data = data;
        }

        public int PageIndex { get; }
        public int PageSize { get; }
        public int TotalCount { get; }
        public IEnumerable<TResult> Data { get; }
    }
}
