namespace ECommerce.Api.Models;

public class CategoryProduct
{
  public Guid CategoryId { get; set; }
  public Category Category { get; set; } = null!;

  public Guid ProductId { get; set; }
  public Product Product { get; set; } = null!;
}
