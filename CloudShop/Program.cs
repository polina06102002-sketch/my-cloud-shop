using CloudShop.Data;
using CloudShop.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Читаем строку подключения из конфигурации (appsettings.json / переменные окружения)
var connString = builder.Configuration.GetConnectionString("DefaultConnection");

// Гибридная архитектура:
// 1. Если строка подключения задана — используем реальную PostgreSQL
// 2. Иначе — временный in-memory список (демо-режим для автономного запуска контейнера)
if (!string.IsNullOrWhiteSpace(connString))
{
    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseNpgsql(connString));
}
else
{
    builder.Services.AddSingleton<List<Product>>(new List<Product>
    {
        new Product { Id = 1, Name = "Игровой ноутбук (демо)", Price = 85000m },
        new Product { Id = 2, Name = "Беспроводная мышь (демо)", Price = 2500m }
    });
}

var app = builder.Build();

// Автосоздание БД и таблицы Products при старте (идемпотентно)
if (!string.IsNullOrWhiteSpace(connString))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Раздача статических файлов (index.html из wwwroot)
app.UseDefaultFiles();
app.UseStaticFiles();

// GET /api/products — список товаров
app.MapGet("/api/products", async (IServiceProvider sp) =>
{
    var db = sp.GetService<AppDbContext>();
    if (db is not null)
        return Results.Ok(await db.Products.AsNoTracking().ToListAsync());

    return Results.Ok(sp.GetRequiredService<List<Product>>());
});

// POST /api/products — добавить товар
app.MapPost("/api/products", async (Product product, IServiceProvider sp) =>
{
    // Серверная валидация (не доверяем только клиенту)
    if (string.IsNullOrWhiteSpace(product.Name) || product.Price <= 0)
        return Results.BadRequest(new { error = "Некорректные данные товара" });

    var db = sp.GetService<AppDbContext>();
    if (db is not null)
    {
        db.Products.Add(product);
        await db.SaveChangesAsync();
        return Results.Created($"/api/products/{product.Id}", product);
    }

    var list = sp.GetRequiredService<List<Product>>();
    product.Id = list.Count == 0 ? 1 : list.Max(p => p.Id) + 1;
    list.Add(product);
    return Results.Created($"/api/products/{product.Id}", product);
});

app.Run();
