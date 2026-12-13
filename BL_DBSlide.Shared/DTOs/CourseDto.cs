using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class CourseDto
    {
        public string CourseId { get; set; } = string.Empty;
        public string CourseName { get; set; } = string.Empty;
        public decimal CourseEcts { get; set; }
        public int ProfessorId { get; set; }
        public string ProfessorFullName { get; set; } = string.Empty;
        public string SectionName { get; set; } = string.Empty;
        public int EnrolledStudentsCount { get; set; }
        public double? AverageResult { get; set; }
    }
}
