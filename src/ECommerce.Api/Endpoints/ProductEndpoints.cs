using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Endpoints;

public static class ProductEndpoints
{
  public static void MapProductEndpoints(this WebApplication app)
  {
    var group = app.MapGroup("/api/v1/products");

    group.MapGet("/", async (AppDbContext dbContext) =>
    {
      return await dbContext.Products
        .Select(p => new ProductDetailsDto(
          p.Id,
          p.Name,
          p.Description,
          p.Price,
          p.Stock,
          p.CategoryProducts.Select(cp => cp.Category.Name).ToList()))
        .AsNoTracking()
        .ToListAsync();
    });

    group.MapGet("/{id:Guid}", async (Guid id, AppDbContext dbContext) =>
    {
      var product = await dbContext.Products
        .Include(p => p.CategoryProducts)
          .ThenInclude(cp => cp.Category)
        .AsNoTracking()
        .FirstOrDefaultAsync(p => p.Id == id);

      if (product is null)
        return Results.NotFound();

      var result = new ProductDetailsDto(
        product.Id,
        product.Name,
        product.Description,
        product.Price,
        product.Stock,
        [.. product.CategoryProducts.Select(cp => cp.Category.Name)]);

      return Results.Ok(result);
    })
    .WithName("GetProductById")
    .WithTags("Products");

    group.MapPost("/", async (CreateProductDto request, AppDbContext dbContext) =>
    {
      var newProduct = new Product
      {
        Name = request.Name,
        Description = request.Description ?? null,
        Price = request.Price,
        Stock = request.Stock
      };

      dbContext.Products.Add(newProduct);
      await dbContext.SaveChangesAsync();

      List<CategoryProduct> categoryProducts = [];

      foreach (var category in request.Categories)
      {
        var newCategoryProduct = new CategoryProduct
        {
          CategoryId = category,
          ProductId = newProduct.Id
        };

        categoryProducts.Add(newCategoryProduct);
      }

      dbContext.CategoryProducts.AddRange(categoryProducts);
      await dbContext.SaveChangesAsync();

      return Results.CreatedAtRoute("GetProductById", new { id = newProduct.Id }, newProduct.Id);
    });
  }
}
