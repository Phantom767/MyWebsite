using System.ComponentModel.DataAnnotations;

namespace MyWebSite.Models;

#nullable disable
public class LoginViewModel
{
    [Required]
    [Display (Name = "Логин")]
    public string UserName { get; set; }
    [Required]
    [DataType(DataType.Password)]
    [Display (Name = "Пароль")]
    public string Password { get; set; }
    [Display (Name = "Запомнить меня")] 
    public bool RememberMe { get; set; }   
    
    public string ReturnUrl { get; set; }
}