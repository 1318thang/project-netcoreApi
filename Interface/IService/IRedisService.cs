using System.Threading.Tasks;

namespace project_ecommers.Interface.IService
{
    public interface IRedisService
    {
        Task<bool> AddToSetAsync(string key, string value);
        Task<bool> IsMemberAsync(string key, string value);
        Task SetCacheAsync<T>(string key, T value, TimeSpan? expiry = null);
        Task<T?> GetCacheAsync<T>(string key);
    }
}
