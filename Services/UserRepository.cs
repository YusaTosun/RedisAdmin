using RedisAdmin.Web.Models;
using StackExchange.Redis;

namespace RedisAdmin.Web.Services
{
    public class UserRepository : BaseRedisRepository<User>
    {
        public UserRepository(RedisService redisService) : base(redisService, "user")
        {
        }

        public void SetFavoriteCategories(int userId, List<int> categoryIds)
        {
            var key = $"{_entityName}:{userId}:categories";
            _db.KeyDelete(key); // clear existing
            if (categoryIds.Any())
            {
                var values = categoryIds.Select(id => (RedisValue)id).ToArray();
                _db.SetAdd(key, values);
            }
        }

        public List<int> GetFavoriteCategories(int userId)
        {
            var key = $"{_entityName}:{userId}:categories";
            var members = _db.SetMembers(key);
            return members.Select(x => (int)x).ToList();
        }

        // Overriding Create/Update/Delete if we needed specific logic, but base is fine for the main Hash.
        // But Update might need to handle the relationship if we passed it in the entity. 
        // For this design, we'll handle relationships explicitly in the Controller via helper methods above.
    }
}
