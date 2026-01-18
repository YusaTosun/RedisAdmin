using Microsoft.AspNetCore.Mvc;
using RedisAdmin.Web.Data;

namespace RedisAdmin.Web.Controllers
{
    public class SeedController : Controller
    {
        private readonly DataSeeder _seeder;

        public SeedController(DataSeeder seeder)
        {
            _seeder = seeder;
        }

        [HttpPost]
        public IActionResult Generate()
        {
            _seeder.Seed();
            return RedirectToAction("Index", "Home");
        }
    }
}
