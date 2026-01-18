using RedisAdmin.Web.Models;

namespace RedisAdmin.Web.Services
{
    public class CategoryRepository : BaseRedisRepository<Category>
    {
        public CategoryRepository(RedisService redisService) : base(redisService, "category")
        {
        }
    }
}
