using System.ComponentModel.DataAnnotations;

namespace RedisAdmin.Web.Models
{
    public class UserViewModel
    {
        public User User { get; set; }
        public List<Category> AllCategories { get; set; } = new List<Category>();
        public List<int> SelectedCategoryIds { get; set; } = new List<int>();
    }
}
