using System.ComponentModel.DataAnnotations;

namespace ITI_System_Project.Models;

public class LoginViewModel
{
    [Required, StringLength(100)]
    [Display(Name = "User name")]
    public string UserName { get; set; } = "";

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = "";

    [Display(Name = "Remember me")]
    public bool RememberMe { get; set; }
}
