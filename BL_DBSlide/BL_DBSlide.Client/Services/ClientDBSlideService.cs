using BL_DBSlide.Shared.DTOs;
using BL_DBSlide.Shared.Interfaces;
using System.Net.Http.Json;

namespace BL_DBSlide.Client.Services
{
    public class ClientDBSlideService(HttpClient http) : IDBSlideService
    {
        public async Task<List<SectionSummaryDto>> GetSectionsSummaryAsync()
        {
            return await http.GetFromJsonAsync<List<SectionSummaryDto>>("api/dbslide/sections") ?? [];
        }

        public async Task<List<StudentDto>> GetStudentsAsync(int? sectionId = null, string? searchTerm = null)
        {
            var queryParams = new List<string>();
            if (sectionId.HasValue && sectionId.Value > 0)
                queryParams.Add($"sectionId={sectionId.Value}");
            if (!string.IsNullOrWhiteSpace(searchTerm))
                queryParams.Add($"search={Uri.EscapeDataString(searchTerm)}");

            var url = "api/dbslide/students";
            if (queryParams.Count > 0)
                url += "?" + string.Join("&", queryParams);

            return await http.GetFromJsonAsync<List<StudentDto>>(url) ?? [];
        }

        public async Task<StudentDetailDto?> GetStudentDetailAsync(int studentId)
        {
            var response = await http.GetAsync($"api/dbslide/students/{studentId}");
            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<StudentDetailDto>();
        }

        public async Task<List<ProfessorDto>> GetProfessorsAsync()
        {
            return await http.GetFromJsonAsync<List<ProfessorDto>>("api/dbslide/professors") ?? [];
        }

        public async Task<List<CourseDto>> GetCoursesAsync()
        {
            return await http.GetFromJsonAsync<List<CourseDto>>("api/dbslide/courses") ?? [];
        }

        public async Task<List<GradeSummaryDto>> GetGradesSummaryAsync()
        {
            return await http.GetFromJsonAsync<List<GradeSummaryDto>>("api/dbslide/grades") ?? [];
        }

    }
}
