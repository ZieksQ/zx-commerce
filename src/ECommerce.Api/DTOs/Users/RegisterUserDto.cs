using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Users;

public sealed record RegisterUserDto(
  [Required]
  [StringLength(maximumLength: 100, ErrorMessage = "Firstname cannot exceed 100 characters.")]
  string FirstName,

  [Required]
  [StringLength(maximumLength: 100, ErrorMessage = "Lastname cannot exceed 100 characters.")]
  string LastName,

  [Required]
  [EmailAddress]
  string Email,

  [Required]
  string Password
);
