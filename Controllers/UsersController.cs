using Microsoft.AspNetCore.Mvc;
using RedisAdmin.Web.Models;
using RedisAdmin.Web.Services;

namespace RedisAdmin.Web.Controllers
{
    public class UsersController : Controller
    {
        private readonly UserRepository _userRepository;
        private readonly CategoryRepository _categoryRepository;

        public UsersController(UserRepository userRepository, CategoryRepository categoryRepository)
        {
            _userRepository = userRepository;
            _categoryRepository = categoryRepository;
        }

        public IActionResult Index()
        {
            var users = _userRepository.GetAll();
            return View(users);
        }

        public IActionResult Create()
        {
            var viewModel = new UserViewModel
            {
                User = new User(),
                AllCategories = _categoryRepository.GetAll().ToList()
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Create(UserViewModel viewModel)
        {
            if (viewModel.User.Name != null && viewModel.User.Email != null) // Basic validation
            {
                _userRepository.Create(viewModel.User);
                _userRepository.SetFavoriteCategories(viewModel.User.Id, viewModel.SelectedCategoryIds);
                return RedirectToAction(nameof(Index));
            }
            
            viewModel.AllCategories = _categoryRepository.GetAll().ToList();
            return View(viewModel);
        }

        public IActionResult Edit(int id)
        {
            var user = _userRepository.GetById(id);
            if (user == null) return NotFound();

            var viewModel = new UserViewModel
            {
                User = user,
                AllCategories = _categoryRepository.GetAll().ToList(),
                SelectedCategoryIds = _userRepository.GetFavoriteCategories(id)
            };
            return View(viewModel);
        }

        [HttpPost]
        public IActionResult Edit(UserViewModel viewModel)
        {
            if (viewModel.User.Name != null)
            {
                 var existing = _userRepository.GetById(viewModel.User.Id);
                 if (existing == null) return NotFound();

                 _userRepository.Update(viewModel.User);
                 _userRepository.SetFavoriteCategories(viewModel.User.Id, viewModel.SelectedCategoryIds);
                 return RedirectToAction(nameof(Index));
            }
            viewModel.AllCategories = _categoryRepository.GetAll().ToList();
            return View(viewModel);
        }

         public IActionResult Delete(int id)
        {
            var user = _userRepository.GetById(id);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost, ActionName("Delete")]
        public IActionResult DeleteConfirmed(int id)
        {
            _userRepository.Delete(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
