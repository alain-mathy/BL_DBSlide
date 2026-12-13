using BL_DBSlide.Shared.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL_DBSlide.Shared.Interfaces
{
    public interface IDBSlideService
    {
        Task<List<SectionSummaryDto>> GetSectionsSummaryAsync();
        Task<List<StudentDto>> GetStudentsAsync(int? sectionId = null, string? searchTerm = null);
        Task<StudentDetailDto?> GetStudentDetailAsync(int studentId);
        Task<List<ProfessorDto>> GetProfessorsAsync();
        Task<List<CourseDto>> GetCoursesAsync();
        Task<List<GradeSummaryDto>> GetGradesSummaryAsync();
    }
}
