using eBookStore.Models;
using Microsoft.EntityFrameworkCore;

namespace eBookStore.Data
{
    public class ContextDB:DbContext
    {
        public ContextDB(DbContextOptions<ContextDB> options) : base(options) { }
        public DbSet<Register> Registers { get; set; }
        public DbSet<categories> Categories { get; set; }
        public DbSet<subcategories> subcategories { get; set; }
        public DbSet<manufacturers> manufacturers { get; set; }
        public DbSet<product> products { get; set; }
        public DbSet<addtocart> addtocart { get; set; }
        public DbSet<appSetting> appSettings { get; set; }
        public DbSet<contactus> ContactUs { get; set; }
        public DbSet<Order> Orderss { get; set; }
        public DbSet<OrderItem> OrderItemss { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<product>()
                .Property(p => p.price)
                .HasPrecision(18, 2);

            modelBuilder.Entity<product>()
                .HasOne(p => p.category)
                .WithMany()
                .HasForeignKey(p => p.categoryId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<product>()
                .HasOne(p => p.manufacturer)
                .WithMany()
                .HasForeignKey(p => p.manufacturerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<product>()
                .HasOne(p => p.subCategory)
                .WithMany()
                .HasForeignKey(p => p.subCategoryId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
