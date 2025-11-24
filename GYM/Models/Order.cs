using System.ComponentModel.DataAnnotations.Schema;

namespace GYM.Models
{
    public class Order
    {
        public int Id { get; set; }
        public float TotalPrice { get; set; }
        public DateTime CreatedAt { get; set; }
        [ForeignKey("User")]
        public int UserId { get; set; }
        public User User { get; set; }=new User();
        public List<OrderItem> OrderItems { get; set; }
    }
}
