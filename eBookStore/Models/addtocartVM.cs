namespace eBookStore.Models
{
    public class addtocartVM
    {
        public int id { get; set; }
        public int productid { get; set; }
        public int quantity { get; set; }
        public decimal unitPrice { get; set; }
        public decimal totalPrice { get; set; }
        public int userid { get; set; }
        public DateTime addedAt { get; set; }
    }
}
