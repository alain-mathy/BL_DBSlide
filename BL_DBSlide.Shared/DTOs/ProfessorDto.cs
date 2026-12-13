using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class ProfessorDto
    {
        public int ProfessorId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int Office { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public int SeniorityYears { get; set; }
        public int Wage { get; set; }
        public int SectionId { get; set; }
        public string SectionName { get; set; } = string.Empty;
        public List<CourseItemDto> Courses { get; set; } = [];
        public decimal TotalEcts => Courses.Sum(c => c.CourseEcts);
    }
}
