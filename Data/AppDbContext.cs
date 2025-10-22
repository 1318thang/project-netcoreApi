using Microsoft.EntityFrameworkCore;
using project_ecommers.DTO;
using project_ecommers.Model;
namespace project_ecommers.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }
        public DbSet<ProductModel> Products { get; set; }
        public DbSet<CartModel> Cart { get; set; }
        public DbSet<userModel> Users { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<RefreshTokenModel> RefreshTokens { get; set; }
        public DbSet<AttributeModel> Attributes { get; set; }
        public DbSet<CategoryAttributeModel> CategoryAttributes { get; set; }
        public DbSet<ProductAttributeValuesModel> ProductAttributeValues { get; set; }
        //public DbSet<ColorProduct> ColorProducts { get; set; }
       
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<RefreshTokenModel>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId);
        }

    }
}
