using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using project_uni.Areas.Identity.Data;
using project_uni.Models;


namespace project_uni.Data;

public class project_uniDB : IdentityDbContext<ApplicationUser>
{
    public project_uniDB(DbContextOptions<project_uniDB> options)
        : base(options)
    {
    }

    public project_uniDB()
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {

        base.OnModelCreating(builder);
        // Customize the ASP.NET Identity model and override the defaults if needed.
        // For example, you can rename the ASP.NET Identity table names and more.
        // Add your customizations after calling base.OnModelCreating(builder);
    }
    public DbSet<OrderItem> OrderItems { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Cart> Carts{ get; set; }
    public DbSet<Image> Images  { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Wishlist> Wishlists { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<ProductColor> productColors { get; set; }
   
    public DbSet<CartItem> CartItems { get; set; }
    public DbSet<WishlistItem> WishlistItems { get; set; }
    public DbSet<Catgory> Catgories { get; set; }
    public DbSet<Color> Colors { get; set; }
    public DbSet<Discountcode> Discountcodes { get; set; }
    public DbSet<Company> Companies { get; set; }



}
