using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseProject.Shared.Models
{
    public class Request
    {
        public int IdRequest { get; set; }
        public DateTime RequestDate { get; set; }
        public string Address { get; set; }
        public int IdUser { get; set; }
        public string TelephoneNumber { get; set; }
        public int CountersNumber { get; set; }
        public string Comment { get; set; }
        public string Master { get; set; }
        public string Status { get; set; }
        public virtual User User { get; set; }
    }
}
