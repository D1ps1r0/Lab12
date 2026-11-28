using System.ComponentModel.DataAnnotations;
namespace ProductCatalogMVC.Models;
public sealed class RegisterInput
{
    [Required(ErrorMessage = "Укажіть електронну пошту."), EmailAddress(ErrorMessage = "Неправильний формат пошти.")]
    public string Email { get; set; } = "";
    [Required, MinLength(8), DataType(DataType.Password)]
    public string Password { get; set; } = "";
    [Compare(nameof(Password), ErrorMessage = "Паролі не збігаються."), DataType(DataType.Password)]
    public string ConfirmPassword { get; set; } = "";
}
public sealed class LoginInput
{
    [Required, EmailAddress]
    public string Email { get; set; } = "";
    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";
}
