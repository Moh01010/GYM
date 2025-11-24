using System.ComponentModel.DataAnnotations.Schema;

namespace GYM.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int Quantity { get; set; }
        [ForeignKey("Order")]
        public int OrderId { get; set; }
        [ForeignKey("Product")]
        public int ProductId { get; set; }
        public virtual Order Order { get; set; }=new Order();
        public virtual Product Product { get; set; } = new Product();
    }
}
