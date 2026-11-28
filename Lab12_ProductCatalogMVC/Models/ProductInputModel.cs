using System.ComponentModel.DataAnnotations;
namespace ProductCatalogMVC.Models;
public sealed class ProductInputModel
{
    [Required(ErrorMessage = "Укажіть назву товару."), StringLength(120, MinimumLength = 2, ErrorMessage = "Назва: 2–120 символів.")]
    public string Name { get; set; } = "";
    [StringLength(700, ErrorMessage = "Опис: до 700 символів.")]
    public string Description { get; set; } = "";
    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Ціна: від 0,01 до 1 000 000.")]
    public decimal Price { get; set; }
    [Range(1, int.MaxValue, ErrorMessage = "Виберіть категорію.")]
    public int CategoryId { get; set; }
}
