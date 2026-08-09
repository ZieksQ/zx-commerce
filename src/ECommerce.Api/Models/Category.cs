namespace ECommerce.Api.Models;

public class Category
{
  public int Id { get; set; }
  public string Name { get; set; } = null!;

  public ICollection<CategoryProduct> CategoryProducts { get; set; } = [];
}
