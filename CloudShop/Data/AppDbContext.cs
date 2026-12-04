using CloudShop.Models;
using Microsoft.EntityFrameworkCore;

namespace CloudShop.Data;

/// <summary>
/// Контекст базы данных — связующее звено между C#-классами и таблицами PostgreSQL.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    /// <summary>Таблица товаров.</summary>
    public DbSet<Product> Products => Set<Product>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>(entity =>
        {
            entity.ToTable("Products");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).HasMaxLength(200).IsRequired();
            // Денежное поле фиксированной точности — обязательно для денег
            entity.Property(p => p.Price).HasColumnType("numeric(18,2)");
        });
    }
}