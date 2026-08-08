namespace ECommerce.Api.Models;

public class Cart : BaseEntity
{
  public Guid UserId { get; set; }
  public User User { get; set; } = null!;
}
