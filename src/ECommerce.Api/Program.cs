using ECommerce.Api.Data;
using ECommerce.Api.Endpoints;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var postgresConnString = builder.Configuration.GetConnectionString("Postgres")
  ?? throw new InvalidOperationException("PostgreSQL Connection string does not exists.");

builder.Services.AddDbContext<AppDbContext>(options => options
    .UseNpgsql(postgresConnString, dbOptions =>
    {
      dbOptions.MigrationsHistoryTable("__EFMigrationsHistory");
    })
    .UseSnakeCaseNamingConvention());

var app = builder.Build();

app.MapUserEndpoints();
app.MapProductEndpoints();

app.Run();
