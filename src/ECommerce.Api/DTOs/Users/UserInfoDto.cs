namespace ECommerce.Api.DTOs.Users;

public sealed record UserInfoDto(
  string FirstName,
  string LastName,
  string Email
);
