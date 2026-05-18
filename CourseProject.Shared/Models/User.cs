using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CourseProject.Shared.Models
{
    public class User
    {
        public int IdUser { get; set; }
        public string UserLogin { get; set; }
        public string UserPassword { get; set; }
        public string UserSurname { get; set; }
        public string UserName { get; set; }
        public string UserPatronymic { get; set; }
        public string TelephoneNumber { get; set; }
        public int IdRole { get; set; }
        public string FullName => $"{UserSurname} {UserName} {UserPatronymic}".Trim();
        public virtual Role Role { get; set; }
        public virtual ICollection<Request> Requests { get; set; }
    }
}
