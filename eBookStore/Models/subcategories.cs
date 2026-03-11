using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

namespace eBookStore.Models
{
    public class subcategories
    {
        public int Id { get; set; }
        public int categoryId { get; set; }
        public string SubName { get; set; }
        [ValidateNever]
        public categories category { get; set; }
    }
}
