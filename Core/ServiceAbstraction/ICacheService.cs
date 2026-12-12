using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceAbstraction
{
    public interface ICacheService
    {
        Task SetAsync(string cacheKey, object response, TimeSpan timeToLive);
        Task<string?> GetAsync(string cacheKey);
    }
}
