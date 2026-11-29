using System;
using System.ComponentModel.DataAnnotations;

namespace GreedFoxShared.RequestsDTO;

public class NewUserRequestDTO
{
    [Required(ErrorMessage ="Заполните поле имя")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage ="Заполните поле фамилии")]
    public string SecondName { get; set; } = string.Empty;

    [Required(ErrorMessage ="Заполните поле отчества")]
    public string Patronymic { get; set; } = string.Empty;

    [Required(ErrorMessage ="Заполните поле даты рождения")]
    public DateTime? DateBirth { get; set; }

    [Required(ErrorMessage ="Заполните поле логина")]
    public string Login { get; set; } = string.Empty;

    [Required(ErrorMessage ="Заполните поле пароля")]
    public string Password { get; set; } = string.Empty;
    public int AdultId { get; set; }
}
