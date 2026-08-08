namespace ECommerce.Api.Models;

public class OrderItems : BaseEntity
{
  public Guid OrderId { get; set; }
  public ICollection<Order> Orders { get; set; } = [];

  public Guid ProductId { get; set; }
  public ICollection<Product> Products { get; set; } = [];

  public int Quantity { get; set; }
  public decimal UnitPrice { get; set; }
}
