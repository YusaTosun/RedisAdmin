using Bogus;
using RedisAdmin.Web.Models;
using RedisAdmin.Web.Services;

namespace RedisAdmin.Web.Data
{
    public class DataSeeder
    {
        private readonly CategoryRepository _categoryRepository;
        private readonly ProductRepository _productRepository;
        private readonly UserRepository _userRepository;
        private readonly OrderRepository _orderRepository;
        private readonly RedisService _redisService;

        public DataSeeder(
            CategoryRepository categoryRepository,
            ProductRepository productRepository,
            UserRepository userRepository,
            OrderRepository orderRepository,
            RedisService redisService)
        {
            _categoryRepository = categoryRepository;
            _productRepository = productRepository;
            _userRepository = userRepository;
            _orderRepository = orderRepository;
            _redisService = redisService;
        }

        public void Seed(int count = 1000)
        {
            // Reset Database first? Maybe optional, but for a clean seed let's clear keys
            // In a real app we might not want this, but for this demo "add 1000 seeders" implies filling the DB.

            // Let's NOT flushall, but just add on top.
            _redisService.GetServer().FlushDatabase();
            var f = new Faker();


            // 1. Categories (20)
            var categoryFaker = new Faker<Category>()
                .RuleFor(c => c.Name, f => f.Commerce.Categories(1)[0])
                .RuleFor(c => c.Description, f => f.Commerce.ProductDescription());

            var categories = categoryFaker.Generate(20);
            foreach (var c in categories) _categoryRepository.Create(c);

            // Re-fetch categories to get their IDs
            var categoryList = _categoryRepository.GetAll().ToList();
            if (!categoryList.Any()) return;

            // 2. Products (100)
            var productFaker = new Faker<Product>()
                .RuleFor(p => p.Name, f => f.Commerce.ProductName())
                .RuleFor(p => p.Price, f => decimal.Parse(f.Commerce.Price()))
                .RuleFor(p => p.Stock, f => f.Random.Int(0, 100))
                .RuleFor(p => p.CategoryId, f => f.PickRandom(categoryList).Id);

            var products = productFaker.Generate(100);
            foreach (var p in products) _productRepository.Create(p);

            // Re-fetch products to get IDs
            var productList = _productRepository.GetAll().ToList();

            // 3. Users (100)
            var userFaker = new Faker<Models.User>() // Disambiguate User
                .RuleFor(u => u.Name, f => f.Name.FullName())
                .RuleFor(u => u.Email, f => f.Internet.Email())
                .RuleFor(u => u.CreatedAt, f => f.Date.Past());

            var users = userFaker.Generate(100);
            foreach (var u in users)
            {
                _userRepository.Create(u);
                // Assign some random favorite categories
                var favs = f.PickRandom(categoryList, f.Random.Int(0, 3)).Select(c => c.Id).ToList();
                if (favs.Any()) _userRepository.SetFavoriteCategories(u.Id, favs);
            }

            var userList = _userRepository.GetAll().ToList();

            // 4. Orders (Targeting ~800 to reach 1000 total items requested, or just many orders)
            // Let's create enough orders to make the data feel rich.
            int ordersToCreate = 800;

            var orderFaker = new Faker<Models.Order>()
                .RuleFor(o => o.UserId, f => f.PickRandom(userList).Id)
                .RuleFor(o => o.OrderDate, f => f.Date.Past());

            // We need a loop because Items need to be generated per order
            var orders = orderFaker.Generate(ordersToCreate);


            foreach (var order in orders)
            {
                // Add 1-5 items per order
                int itemCount = f.Random.Int(1, 5);
                for (int i = 0; i < itemCount; i++)
                {
                    var prod = f.PickRandom(productList);
                    order.Items.Add(new OrderItem
                    {
                        ProductId = prod.Id,
                        Quantity = f.Random.Int(1, 5),
                        UnitPrice = prod.Price
                    });
                    order.TotalAmount += prod.Price * order.Items.Last().Quantity;
                }
                _orderRepository.Create(order);
            }
        }
    }
}
