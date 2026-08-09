namespace ECommerce.Api.Models;

public class Product : BaseEntity
{
  public string Name { get; set; } = string.Empty;
  public string? Description { get; set; } = null;

  public decimal Price { get; set; }
  public int Stock { get; set; }

  public ICollection<CategoryProduct> CategoryProducts { get; set; } = [];
  public ICollection<CartItem> CartItems { get; set; } = [];
  public ICollection<OrderItem> OrderItems { get; set; } = [];
}
