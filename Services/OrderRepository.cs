using RedisAdmin.Web.Models;
using StackExchange.Redis;
using Order = RedisAdmin.Web.Models.Order; // Resolve ambiguity with StackExchange.Redis.Order

namespace RedisAdmin.Web.Services
{
    public class OrderRepository : BaseRedisRepository<Order>
    {
        public OrderRepository(RedisService redisService) : base(redisService, "order")
        {
        }

        public override void Create(Order order)
        {
            // 1. Generate Order ID
            var orderId = (int)_db.StringIncrement(KeyIdCounter());
            order.Id = orderId;
            order.OrderDate = DateTime.UtcNow;

            // 2. Save Order Hash
            base.SaveToHash(order, orderId);

            // 3. Save Order Items
            foreach (var item in order.Items)
            {
                // Generate Item ID
                var itemId = (int)_db.StringIncrement("global:nextOrderItemId");
                item.Id = itemId;
                item.OrderId = orderId;

                // Save Item Hash manually since we don't have a generic repo for it here
                var itemKey = $"orderitem:{itemId}";
                _db.HashSet(itemKey, new HashEntry[]
                {
                    new HashEntry("Id", item.Id),
                    new HashEntry("OrderId", item.OrderId),
                    new HashEntry("ProductId", item.ProductId),
                    new HashEntry("Quantity", item.Quantity),
                    new HashEntry("UnitPrice", (double)item.UnitPrice)
                });

                // Link Item to Order
                _db.SetAdd($"order:{orderId}:items", itemId);
            }

            // 4. Indexing relationships
            _db.SetAdd(KeyAll(), orderId);
            _db.SetAdd($"user:{order.UserId}:orders", orderId);
        }

        public override Order? GetById(int id)
        {
            var order = base.GetById(id);
            if (order == null) return null;

            // Rehydrate Items
            var itemIds = _db.SetMembers($"order:{id}:items");
            foreach (var itemIdVal in itemIds)
            {
                 int itemId = (int)itemIdVal;
                 var itemHash = _db.HashGetAll($"orderitem:{itemId}");
                 if (itemHash.Length > 0)
                 {
                     var item = new OrderItem();
                     foreach (var entry in itemHash)
                     {
                         if (entry.Name == "Id") item.Id = (int)entry.Value;
                         else if (entry.Name == "OrderId") item.OrderId = (int)entry.Value;
                         else if (entry.Name == "ProductId") item.ProductId = (int)entry.Value;
                         else if (entry.Name == "Quantity") item.Quantity = (int)entry.Value;
                         else if (entry.Name == "UnitPrice") item.UnitPrice = (decimal)entry.Value;
                     }
                     order.Items.Add(item);
                 }
            }
            return order;
        }
        
        // Delete needs to clean up items too, implemented simply here
        public override void Delete(int id)
        {
            var order = GetById(id);
            if (order != null)
            {
                // Delete Items
                foreach(var item in order.Items)
                {
                    _db.KeyDelete($"orderitem:{item.Id}");
                }
                _db.KeyDelete($"order:{id}:items");
                _db.SetRemove($"user:{order.UserId}:orders", id);
            }
            base.Delete(id);
        }
    }
}
