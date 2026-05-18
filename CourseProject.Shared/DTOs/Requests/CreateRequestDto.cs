using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace CourseProject.Shared.DTOs.Requests
{
    public class CreateRequestDto
    {
        [Required(ErrorMessage = "Адрес обязателен")]
        [StringLength(200, MinimumLength = 5)]
        public string Address { get; set; }

        [Required]
        [Range(1, 100, ErrorMessage = "Количество счетчиков должно быть от 1 до 100")]
        public int CountersNumber { get; set; }

        [Phone]
        [StringLength(20)]
        public string TelephoneNumber { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }
    }

}
