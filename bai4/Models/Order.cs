using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace bai4.Models
{
    public class Order
    {
        public int Id { get; set; }
        
        public string UserId { get; set; }
        [ForeignKey("UserId")]
        public ApplicationUser User { get; set; }
        
        public DateTime OrderDate { get; set; }
        
        public decimal TotalPrice { get; set; }
        
        [Required]
        public string ShippingAddress { get; set; }
        
        public string Notes { get; set; }
        
        public string PaymentMethod { get; set; }
        
        public string PaymentStatus { get; set; }
        
        public List<OrderDetail> OrderDetails { get; set; }
    }
}
