using System.ComponentModel.DataAnnotations;

namespace CloudShop.Models;

/// <summary>
/// Модель товара. EF Core автоматически создаст таблицу Products в PostgreSQL.
/// </summary>
public class Product
{
    /// <summary>Первичный ключ, генерируется БД автоматически.</summary>
    public int Id { get; set; }

    /// <summary>Название товара — обязательное поле.</summary>
    [Required(ErrorMessage = "Введите название товара")]
    [StringLength(200, MinimumLength = 1, ErrorMessage = "Название должно быть от 1 до 200 символов")]
    public string Name { get; set; } = string.Empty;

    /// <summary>Цена товара в рублях, строго больше нуля.</summary>
    [Range(0.01, 1_000_000_000, ErrorMessage = "Цена должна быть больше нуля")]
    public decimal Price { get; set; }
}