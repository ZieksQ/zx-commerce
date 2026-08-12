using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Data;

public class AppDbContext : DbContext
{
  public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

  public DbSet<User> Users => Set<User>();
  public DbSet<Product> Products => Set<Product>();
  public DbSet<Category> Categories => Set<Category>();
  public DbSet<CategoryProduct> CategoryProducts => Set<CategoryProduct>();
  public DbSet<Cart> Carts => Set<Cart>();
  public DbSet<CartItem> CartItems => Set<CartItem>();
  public DbSet<Order> Orders => Set<Order>();
  public DbSet<OrderItem> OrderItems => Set<OrderItem>();

  // protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder) => optionsBuilder
  //   .UseNpgsql()
  //   .UseSnakeCaseNamingConvention();

  protected override void OnModelCreating(ModelBuilder modelBuilder)
  {
    modelBuilder.Entity<User>()
      .HasKey(u => u.Id);

    modelBuilder.Entity<User>()
      .HasIndex(u => u.Email)
      .IsUnique();

    // According to RFC 5321 and 5322, the max length of an email is 254 characters
    modelBuilder.Entity<User>()
      .Property(u => u.Email)
      .HasMaxLength(254);

    // BCrypt uses VARCHAR(60) ASP.NET Core Identity uses VARCHAR(84). 255 for future-proofing
    modelBuilder.Entity<User>()
      .Property(u => u.PasswordHash)
      .HasMaxLength(255);

    modelBuilder.Entity<User>()
      .Property(u => u.FirstName)
      .HasMaxLength(100);

    modelBuilder.Entity<User>()
      .Property(u => u.LastName)
      .HasMaxLength(100);

    modelBuilder.Entity<Product>()
      .HasKey(p => p.Id);

    modelBuilder.Entity<Product>()
      .Property(p => p.Name)
      .IsRequired()
      .HasMaxLength(255);

    modelBuilder.Entity<Product>()
      .Property(p => p.Price)
      .HasPrecision(18, 4)
      .IsRequired();

    modelBuilder.Entity<Product>()
      .Property(p => p.Stock)
      .IsRequired();

    modelBuilder.Entity<Category>()
      .HasKey(c => c.Id);

    modelBuilder.Entity<Category>()
      .HasIndex(c => c.Name)
      .IsUnique();

    modelBuilder.Entity<Category>()
      .Property(c => c.Name)
      .IsRequired()
      .HasMaxLength(50);

    modelBuilder.Entity<CategoryProduct>()
      .HasKey(cp => new { cp.CategoryId, cp.ProductId });

    modelBuilder.Entity<CategoryProduct>()
      .HasOne(cp => cp.Category)
      .WithMany(c => c.CategoryProducts)
      .HasForeignKey(cp => cp.CategoryId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<CategoryProduct>()
      .HasOne(cp => cp.Product)
      .WithMany(p => p.CategoryProducts)
      .HasForeignKey(cp => cp.ProductId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<Cart>()
      .HasKey(c => c.Id);

    modelBuilder.Entity<Cart>()
      .HasOne(c => c.User)
      .WithOne()
      .HasForeignKey<Cart>(c => c.UserId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<CartItem>()
      .HasKey(ci => ci.Id);

    modelBuilder.Entity<CartItem>()
      .HasOne(ci => ci.Cart)
      .WithMany(c => c.CartItems)
      .HasForeignKey(ci => ci.CartId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<CartItem>()
      .HasOne(ci => ci.Product)
      .WithMany(p => p.CartItems)
      .HasForeignKey(ci => ci.ProductId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<CartItem>()
      .Property(ci => ci.Quantity)
      .HasDefaultValue(0);

    modelBuilder.Entity<Order>()
      .HasKey(o => o.Id);

    modelBuilder.Entity<Order>()
      .Property(o => o.TotalPrice)
      .HasPrecision(18, 4)
      .IsRequired();

    modelBuilder.Entity<Order>()
      .Property(o => o.DeliveryAddress)
      .HasMaxLength(255)
      .IsRequired();

    modelBuilder.Entity<Order>()
      .HasOne(o => o.User)
      .WithMany()
      .HasForeignKey(o => o.UserId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<OrderItem>()
      .HasKey(oi => oi.Id);

    modelBuilder.Entity<OrderItem>()
      .HasOne(oi => oi.Order)
      .WithMany(o => o.OrderItems)
      .HasForeignKey(oi => oi.OrderId)
      .OnDelete(DeleteBehavior.Cascade);

    modelBuilder.Entity<OrderItem>()
      .HasOne(oi => oi.Product)
      .WithMany(p => p.OrderItems)
      .HasForeignKey(oi => oi.ProductId)
      .OnDelete(DeleteBehavior.Restrict);

    modelBuilder.Entity<OrderItem>()
      .Property(oi => oi.Quantity)
      .HasDefaultValue(1);
  }
}
