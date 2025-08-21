using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Logging;
using MyBank.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace MyBank.Infrastructure.Caching
{
    public class CacheService : ICacheService
    {
        private readonly IDistributedCache _cache;
        private readonly ILogger<CacheService> _logger;
        private readonly JsonSerializerOptions _serializerOptions;

        public CacheService(IDistributedCache cache,
                            ILogger<CacheService> logger,
                            JsonSerializerOptions serializerOptions)
        {
            _cache = cache;
            _logger = logger;
            _serializerOptions = serializerOptions;
        }
        public async Task<T?> GetAsync<T>(string Key, CancellationToken cancellationToken = default) where T : class
        {
            try
            {
                var cached = await _cache.GetAsync(Key, cancellationToken);
                if (cached == null || cached.Length == 0)
                    return null;

                var json = Encoding.UTF8.GetString(cached);

                return JsonSerializer.Deserialize<T>(json, _serializerOptions);

                //return JsonSerializer.Deserialize<T>(cached, _serializerOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving data from cache for key: {Key}", Key);
                return null;
            }
        }

        public Task RemoveAsync(string key, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default) where T : class
        {
            try
            {
                var options = new DistributedCacheEntryOptions();

                if (expiration.HasValue)
                    options.SetSlidingExpiration(expiration.Value);
                else
                    options.SetSlidingExpiration(TimeSpan.FromMinutes(30)); // Default 30 minutes

                var serialized = JsonSerializer.Serialize(value, _serializerOptions);
                await _cache.SetStringAsync(key, serialized, options, cancellationToken);
            
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error storing data in cache for key: {Key}", key);
               
            }
        }
    }
}
