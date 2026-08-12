using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Users;
using ECommerce.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Endpoints;

public static class UserEndpoints
{
  public static void MapUserEndpoints(this WebApplication app)
  {
    var group = app.MapGroup("/api/v1/users");

    group.MapGet("/", async (AppDbContext dbContext) =>
    {
      var users = await dbContext.Users
        .ToListAsync();

      return Results.Ok(users);
    })
    .WithTags("Users");

    group.MapGet("/{id:Guid}", async (Guid id, AppDbContext dbContext) =>
    {
      var user = await dbContext.Users
        .Where(u => u.Id == id)
        .Select(u => new UserInfoDto(
          u.FirstName,
          u.LastName,
          u.Email
        ))
        .SingleOrDefaultAsync();
    })
    .WithName("GetUserById")
    .WithTags("Users");

    group.MapPost("/", async (RegisterUserDto request, AppDbContext dbContext) =>
    {
      var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

      var user = new User
      {
        FirstName = request.FirstName,
        LastName = request.LastName,
        Email = request.Email,
        PasswordHash = passwordHash
      };

      dbContext.Users.Add(user);
      await dbContext.SaveChangesAsync();

      return Results.CreatedAtRoute("GetUserById", new { id = user.Id }, user.Id);
    })
    .WithTags("Users");
  }
}
