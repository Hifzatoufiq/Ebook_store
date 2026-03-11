namespace eBookStore.Models
{
    public class product
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public string imagepath { get; set; }
        public int quantity { get; set; }
        public string productCode { get; set; }

        //Foreign keys
        public int categoryId { get; set; }
        public int manufacturerId { get; set; }
        public int subCategoryId { get; set; }

        //Navigation Properties
        public categories category { get; set; }
        public manufacturers manufacturer { get; set; }
        public subcategories subCategory { get; set; }
    }
}
