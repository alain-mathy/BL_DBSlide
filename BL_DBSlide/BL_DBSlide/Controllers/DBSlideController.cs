using BL_DBSlide.Shared.DTOs;
using BL_DBSlide.Shared.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BL_DBSlide.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DBSlideController(IDBSlideService dbSlideService) : ControllerBase
    {
        // GET: api/dbslide/sections
        [HttpGet("sections")]
        public async Task<ActionResult<List<SectionSummaryDto>>> GetSections()
        {
            var sections = await dbSlideService.GetSectionsSummaryAsync();
            return Ok(sections);
        }

        // GET: api/dbslide/students?sectionId=1010&search=john
        [HttpGet("students")]
        public async Task<ActionResult<List<StudentDto>>> GetStudents(
            [FromQuery] int? sectionId,
            [FromQuery] string? search)
        {
            var students = await dbSlideService.GetStudentsAsync(sectionId, search);
            return Ok(students);
        }

        // GET: api/dbslide/students/10
        [HttpGet("students/{id:int}")]
        public async Task<ActionResult<StudentDetailDto>> GetStudentDetail(int id)
        {
            var detail = await dbSlideService.GetStudentDetailAsync(id);
            if (detail == null)
                return NotFound($"Étudiant #{id} introuvable.");

            return Ok(detail);
        }

        // GET: api/dbslide/professors
        [HttpGet("professors")]
        public async Task<ActionResult<List<ProfessorDto>>> GetProfessors()
        {
            var professors = await dbSlideService.GetProfessorsAsync();
            return Ok(professors);
        }

        // GET: api/dbslide/courses
        [HttpGet("courses")]
        public async Task<ActionResult<List<CourseDto>>> GetCourses()
        {
            var courses = await dbSlideService.GetCoursesAsync();
            return Ok(courses);
        }

        // GET: api/dbslide/grades
        [HttpGet("grades")]
        public async Task<ActionResult<List<GradeSummaryDto>>> GetGrades()
        {
            var grades = await dbSlideService.GetGradesSummaryAsync();
            return Ok(grades);
        }

    }
}
