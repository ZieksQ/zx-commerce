namespace ECommerce.Api.Models;

public class CartItems : BaseEntity
{
  public Guid CartId { get; set; }
  public ICollection<Cart> Carts { get; set; } = [];

  public Guid ProductId { get; set; }
  public ICollection<Product> Products { get; set; } = [];

  public int Quantity { get; set; }
}
