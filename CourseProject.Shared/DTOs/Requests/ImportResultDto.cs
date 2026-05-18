using System;
using System.Collections.Generic;
using System.Text;

namespace CourseProject.Shared.DTOs.Requests
{
    public class ImportResultDto
    {
        public int ImportedCount { get; set; }
        public int SkippedCount { get; set; }
        public int ErrorCount { get; set; }
    }
}
