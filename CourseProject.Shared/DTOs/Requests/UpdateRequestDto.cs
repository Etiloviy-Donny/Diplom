using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseProject.Shared.DTOs.Requests
{
    public class UpdateRequestDto
    {
        [StringLength(200)]
        public string Address { get; set; }

        [Range(1, 100)]
        public int CountersNumber { get; set; }

        [StringLength(500)]
        public string Comment { get; set; }

        public string Master { get; set; }

        public string Status { get; set; }
    }
}
