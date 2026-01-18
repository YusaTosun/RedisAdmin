using System.ComponentModel.DataAnnotations;

namespace RedisAdmin.Web.Models
{
    public class Order
    {
        public int Id { get; set; }
        public int UserId { get; set; } // Foreign Key
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal TotalAmount { get; set; }
        public List<OrderItem> Items { get; set; } = new List<OrderItem>();
    }
}
