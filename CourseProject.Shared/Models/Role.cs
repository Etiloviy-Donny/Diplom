using System;
using System.Collections.Generic;
using System.Text;

namespace CourseProject.Shared.Models
{
    public class Role
    {
        public int IdRole { get; set; }
        public string RoleName { get; set; }
        public virtual ICollection<User> Users { get; set; }
    }
}
