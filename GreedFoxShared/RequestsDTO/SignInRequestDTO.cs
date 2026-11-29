using System;
using System.ComponentModel.DataAnnotations;

namespace GreedFoxShared.RequestsDTO;

public class SignInRequestDTO
{
    [Required(ErrorMessage ="Заполните логин")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage ="Заполните пароль")]
    public string Password { get; set; } = string.Empty;

}
