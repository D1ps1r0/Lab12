using System.ComponentModel.DataAnnotations;
namespace ProductCatalogMVC.Models;
public sealed class Category
{
    public int Id { get; set; }
    [Required, StringLength(70)]
    public string Name { get; set; } = "";
    public List<Product> Products { get; set; } = new();
}
