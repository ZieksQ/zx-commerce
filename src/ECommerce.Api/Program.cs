using ECommerce.Api.Data;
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

app.Run();
