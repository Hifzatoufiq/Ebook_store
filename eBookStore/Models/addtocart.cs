using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace eBookStore.Models
{
    public class addtocart
    {
        // Coloumns
        public int id { get; set; }
        public int productid { get; set; }
        public int quantity { get; set; }
        public decimal unitPrice { get; set; }
        public decimal totalPrice { get; set; }
        public int userid { get; set; }
        public DateTime addedAt { get; set; }

        // Navigation Properties
        public Register user { get; set; }
        public product product { get; set; }

    }
}
