namespace ECommerce.Api.DTOs.Products;

public sealed record ProductDetailsDto(
  Guid Id,
  string Name,
  string? Description,
  decimal Price,
  int Stock,
  ICollection<string> Category
);
