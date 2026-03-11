using Microsoft.EntityFrameworkCore.Storage.ValueConversion.Internal;

namespace eBookStore.Models
{
    public class contactus
    {
        public int id { get; set; }
        public string name { get; set; }
        public string email { get; set; }
        public string message { get; set; }
    }
}
