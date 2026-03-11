using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace eBookStore.Models
{
    public class productVM
    {
        public int id { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public IFormFile image { get; set; }
        public int quantity { get; set; }
        public string productCode { get; set; }

        //Foreign keys
        public int categoryId { get; set; }
        public int manufacturerId { get; set; }
        public int subCategoryId { get; set; }

        public string? existingImagePath { get; set; }


    }
}
