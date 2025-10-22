using project_ecommers.Interface.IService;
using StackExchange.Redis;
using System.Text.Json;

namespace project_ecommers.Service
{
    public class RedisService : IRedisService
    {
        private readonly IDatabase _db;

        public RedisService(IConfiguration configuration)
        {
            var redis = ConnectionMultiplexer.Connect(configuration.GetConnectionString("Redis"));
            _db = redis.GetDatabase();
        }
        public async Task<bool> AddToSetAsync(string key, string value)
        {
            try
            {
                return await _db.SetAddAsync(key, value);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<T?> GetCacheAsync<T>(string key)
        {
            try
            {
                var json = await _db.StringGetAsync(key);
                if (json.IsNullOrEmpty) return default;
                return JsonSerializer.Deserialize<T>(json!);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }

        public async Task<bool> IsMemberAsync(string key, string value)
        {
            try
            {
                return await _db.SetContainsAsync(key, value);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
          
        }

        public async Task SetCacheAsync<T>(string key, T value, TimeSpan? expiry = null)
        {
            try
            {
                var json = JsonSerializer.Serialize(value);
               await _db.StringSetAsync(key, json, expiry);
            }
            catch(Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw;
            }
        }
    }
}
