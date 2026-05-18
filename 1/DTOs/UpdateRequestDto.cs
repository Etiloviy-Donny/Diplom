using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseProject.Shared.DTOs
{
    public class UpdateRequestDto
    {
        public string Address { get; set; }
        public int CountersNumber { get; set; }
        public string Comment { get; set; }
        public string Master { get; set; }
        public string Status { get; set; }
    }
}
