using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Products;

public sealed record CreateProductDto(
    [Required]
    [StringLength(maximumLength: 255, ErrorMessage = "Product Name cannot exceed 255 characters.")]
    string Name,
    string? Description,

    [Required]
    [Range(0, double.MaxValue, ErrorMessage = "Price cannot be negative.")]
    decimal Price,

    [Required]
    [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be negative.")]
    int Stock,

    [MaxLength(10, ErrorMessage = "Maximum categories exceeded.")]
    List<int> Categories
);
