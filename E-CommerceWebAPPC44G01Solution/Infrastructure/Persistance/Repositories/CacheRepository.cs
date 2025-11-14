using DomianLayer.Contracts;
using StackExchange.Redis;
using System;
using System.Threading.Tasks;

namespace Persistance.Repositories
{
    public class CacheRepository(IConnectionMultiplexer connection) : ICashRepository
    {
         readonly IDatabase _database= connection.GetDatabase();

        public async Task<string?> GetAsync(string cacheKey)
        {
            var cacheValue = await _database.StringGetAsync(cacheKey);
            return cacheValue.IsNullOrEmpty ? null : cacheValue.ToString();
        }

        public async Task SetAsync(string cacheKey, string cacheValue, TimeSpan timeToLive)
        {
            await _database.StringSetAsync(cacheKey, cacheValue, timeToLive);
        }

        
    }
}
