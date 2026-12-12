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
    }
}
