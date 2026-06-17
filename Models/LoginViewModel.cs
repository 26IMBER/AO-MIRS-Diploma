using System.ComponentModel.DataAnnotations;

namespace Helpdeskwebsite.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Введите корпоративный Email")]
        [EmailAddress(ErrorMessage = "Некорректный формат Email")]
        [Display(Name = "Электронная почта")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Введите пароль")]
        [DataType(DataType.Password)]
        [Display(Name = "Пароль")]
        public string Password { get; set; }
    }
}
