using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Helpdeskwebsite.Models
{
    public class Phone
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Номер телефона обязателен")]
        [StringLength(20)]
        [Display(Name = "Номер")]
        public string Number { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Тип связи")]
        public string PhoneType { get; set; } // Внутренний, Мобильный, Городской

        [Required]
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
