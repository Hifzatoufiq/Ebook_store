using System.ComponentModel.DataAnnotations.Schema;

namespace eBookStore.Models
{
    public class Order
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public string CustomerName { get; set; }

        public string Email { get; set; }

        public string Phone { get; set; }

        public string Address { get; set; }

        public double Distance { get; set; }

        public decimal DeliveryCharges { get; set; }

        public decimal TotalAmount { get; set; }

        public string PaymentType { get; set; }

        public string OrderStatus { get; set; } = "Pending";

        public DateTime OrderDate { get; set; }
        [NotMapped]
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}
