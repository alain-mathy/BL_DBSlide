using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.DTOs
{
    public class StudentDetailDto
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string FullName => $"{FirstName} {LastName}".Trim();
        public string Login { get; set; } = string.Empty;
        public DateTime? BirthDate { get; set; }
        public int? YearResult { get; set; }
        public string GradeLetter { get; set; } = "-";
        public bool IsSectionDelegate { get; set; }

        // Informations Section
        public int? SectionId { get; set; }
        public string SectionName { get; set; } = "Aucune section";

        // Informations Cours (jointure avec Course et Professor)
        public string CourseId { get; set; } = string.Empty;
        public string CourseName { get; set; } = "Cours non trouvé";
        public decimal? CourseEcts { get; set; }
        public string ProfessorFullName { get; set; } = "Non assigné";
        public string ProfessorEmail { get; set; } = string.Empty;
    }
}
