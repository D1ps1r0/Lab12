using System.ComponentModel.DataAnnotations;
namespace ProductCatalogMVC.Models;
public sealed class Product
{
    public int Id { get; set; }
    [Required, StringLength(120)]
    public string Name { get; set; } = "";
    [StringLength(700)]
    public string Description { get; set; } = "";
    [Range(typeof(decimal), "0.01", "1000000")]
    public decimal Price { get; set; }
    public int CategoryId { get; set; }
    public Category? Category { get; set; }
}
