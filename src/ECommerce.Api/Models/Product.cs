namespace ECommerce.Api.Models;

public class Product : BaseEntity
{
  public string Name { get; set; } = string.Empty;
  public string Description { get; set; } = string.Empty;

  public int CategoryId { get; set; }
  public ICollection<Category> Categories { get; set; } = [];

  public decimal Price { get; set; }
  public int Stock { get; set; }
}
