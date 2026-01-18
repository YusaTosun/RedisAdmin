using RedisAdmin.Web.Models;
using StackExchange.Redis;

namespace RedisAdmin.Web.Services
{
    public class ProductRepository : BaseRedisRepository<Product>
    {
        public ProductRepository(RedisService redisService) : base(redisService, "product")
        {
        }

        public override void Create(Product entity)
        {
            base.Create(entity);
            // Index by Category
            var categoryKey = $"category:{entity.CategoryId}:products";
            _db.SetAdd(categoryKey, entity.Id);
            
            // Index by Price (Sorted Set)
            _db.SortedSetAdd("product:price", entity.Id, (double)entity.Price);
        }

        public override void Delete(int id)
        {
            var product = GetById(id);
            if (product != null)
            {
                 var categoryKey = $"category:{product.CategoryId}:products";
                 _db.SetRemove(categoryKey, id);
                 _db.SortedSetRemove("product:price", id);
            }
            base.Delete(id);
        }

        public override void Update(Product entity)
        {
            var oldProduct = GetById(entity.Id);
            if (oldProduct != null)
            {
                // If category changed, move it
                if (oldProduct.CategoryId != entity.CategoryId)
                {
                     _db.SetRemove($"category:{oldProduct.CategoryId}:products", entity.Id);
                     _db.SetAdd($"category:{entity.CategoryId}:products", entity.Id);
                }
                
                // Update Price Index
                if (oldProduct.Price != entity.Price)
                {
                     _db.SortedSetAdd("product:price", entity.Id, (double)entity.Price);
                }
            }
            base.Update(entity);
        }
    }
}
