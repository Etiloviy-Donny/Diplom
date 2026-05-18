using System;
using System.Collections.Generic;
using System.Text;

namespace CourseProject.Shared.DTOs.Requests
{
    public class SearchRequestDto
    {
        public string Query { get; set; }
        public string SearchBy { get; set; } = "all";
    }
}
