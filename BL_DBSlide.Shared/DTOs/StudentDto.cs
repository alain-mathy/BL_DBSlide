using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class StudentDto
    {
        public int StudentId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Login { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public int? YearResult { get; set; }
        public string GradeLetter { get; set; } = "-"; // Calculé via la table Grade !
        public string CourseId { get; set; } = string.Empty;
        public int? SectionId { get; set; }
        public string SectionName { get; set; } = "Aucune section";
    }
}
