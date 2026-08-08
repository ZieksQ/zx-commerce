namespace ECommerce.Api.Models;

public class Order : BaseEntity
{
  public decimal TotalPrice { get; set; }
  public string DeliveryAddress { get; set; } = null!;

  public ICollection<OrderItem> OrderItems { get; set; } = [];
}
