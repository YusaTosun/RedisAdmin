using System.ComponentModel.DataAnnotations;

namespace RedisAdmin.Web.Models
{
    public class CreateOrderViewModel
    {
        public int UserId { get; set; }
        
        // Simple structure to bind form data for multiple items
        public List<int> ProductIds { get; set; } = new List<int>();
        public List<int> Quantities { get; set; } = new List<int>();
    }
}
