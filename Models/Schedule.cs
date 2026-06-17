using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Helpdeskwebsite.Models
{
    public class Schedule
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Дата дежурства")]
        public DateTime DutyDate { get; set; }

        [Required]
        [StringLength(30)]
        [Display(Name = "Смена")]
        public string ShiftType { get; set; } // Дневная, Ночная

        [Required]
        public int EmployeeId { get; set; }
        [ForeignKey("EmployeeId")]
        public Employee? Employee { get; set; }
    }
}
