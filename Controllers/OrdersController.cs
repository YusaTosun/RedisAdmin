using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using RedisAdmin.Web.Models;
using RedisAdmin.Web.Services;

namespace RedisAdmin.Web.Controllers
{
    public class OrdersController : Controller
    {
        private readonly OrderRepository _orderRepository;
        private readonly UserRepository _userRepository;
        private readonly ProductRepository _productRepository;

        public OrdersController(OrderRepository orderRepository, UserRepository userRepository, ProductRepository productRepository)
        {
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _productRepository = productRepository;
        }

        public IActionResult Index()
        {
            var orders = _orderRepository.GetAll();
            // TODO: Ideally map User Names here, but for now just showing IDs or we can fetch them
            return View(orders);
        }

        public IActionResult Details(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order == null) return NotFound();
            
            // Rehydrate User/Product names for display? 
            // For simplicity, we just show IDs in this MVP, 
            // but let's fetch User name at least
            ViewBag.UserName = _userRepository.GetById(order.UserId)?.Name ?? "Unknown";
            
            // Map product names to items
            ViewBag.ProductNames = new Dictionary<int, string>();
            foreach(var item in order.Items)
            {
                if (!ViewBag.ProductNames.ContainsKey(item.ProductId))
                {
                    var p = _productRepository.GetById(item.ProductId);
                    if (p != null) ((Dictionary<int, string>)ViewBag.ProductNames).Add(item.ProductId, p.Name);
                }
            }

            return View(order);
        }

        public IActionResult Create()
        {
            ViewBag.Users = new SelectList(_userRepository.GetAll(), "Id", "Name");
            ViewBag.Products = _productRepository.GetAll(); // Pass full list for JS to use
            return View();
        }

        [HttpPost]
        public IActionResult Create(CreateOrderViewModel model)
        {
            if (model.UserId > 0 && model.ProductIds.Any())
            {
                var order = new Order
                {
                    UserId = model.UserId,
                    TotalAmount = 0
                };

                for (int i = 0; i < model.ProductIds.Count; i++)
                {
                    int pid = model.ProductIds[i];
                    int qty = model.Quantities[i];
                    if (pid > 0 && qty > 0)
                    {
                        var product = _productRepository.GetById(pid);
                        if (product != null)
                        {
                            order.Items.Add(new OrderItem
                            {
                                ProductId = pid,
                                Quantity = qty,
                                UnitPrice = product.Price
                            });
                            order.TotalAmount += product.Price * qty;
                        }
                    }
                }

                _orderRepository.Create(order);
                return RedirectToAction(nameof(Index));
            }

            ViewBag.Users = new SelectList(_userRepository.GetAll(), "Id", "Name");
            ViewBag.Products = _productRepository.GetAll();
            return View(model);
        }
        
         public IActionResult Delete(int id)
        {
            var order = _orderRepository.GetById(id);
            if (order == null) return NotFound();
            return View(order);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _orderRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
