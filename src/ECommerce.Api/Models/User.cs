namespace ECommerce.Api.Models;

public class User : BaseEntity
{
  public string Email { get; set; } = null!;
  public string FirstName { get; set; } = null!;
  public string LastName { get; set; } = null!;
  public string PasswordHash { get; set; } = null!;
}
