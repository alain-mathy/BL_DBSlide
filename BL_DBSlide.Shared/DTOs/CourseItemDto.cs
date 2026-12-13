using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class CourseItemDto
    {
        public string CourseId { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public decimal CourseEcts { get; set; }
    }
}
