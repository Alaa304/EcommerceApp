using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomianLayer.Contracts
{
    public interface ICashRepository
    {
        Task<string?>GetAsync(string cacheKey);

        Task SetAsync(string cacheKey,string cachValue,TimeSpan TimeToLive);
    }
}
