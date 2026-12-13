using BL_DBSlide.Data;
using BL_DBSlide.Shared.DTOs;
using BL_DBSlide.Shared.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BL_DBSlide.Services
{
    public class ServerDBSlideService(AppDbContext context) : IDBSlideService
    {
        public async Task<List<SectionSummaryDto>> GetSectionsSummaryAsync()
        {
            // Récupération des sections avec statistiques calculées en base
            var sections = await context.Sections
                .AsNoTracking()
                .Select(s => new SectionSummaryDto
                {
                    SectionId = s.Section_Id,
                    SectionName = s.Section_Name ?? "Sans nom",
                    StudentCount = s.Students.Count,
                    AverageResult = s.Students.Any(st => st.Year_Result.HasValue)
                        ? Math.Round(s.Students.Average(st => st.Year_Result!.Value), 2)
                        : 0,
                    DelegateName = context.Students
                        .Where(st => st.Student_Id == s.Delegate_Id)
                        .Select(st => st.First_Name + " " + st.Last_Name)
                        .FirstOrDefault() ?? "Non assigné"
                })
                .OrderBy(s => s.SectionId)
                .ToListAsync();

            return sections;
        }

        public async Task<List<StudentDto>> GetStudentsAsync(int? sectionId = null, string? searchTerm = null)
        {
            // 1. Charger les tranches de notes en mémoire (table très petite)
            var grades = await context.Grades.AsNoTracking().ToListAsync();

            // 2. Construire la requête filtrable sur les étudiants
            var query = context.Students
                .AsNoTracking()
                .Include(s => s.Section)
                .AsQueryable();

            if (sectionId.HasValue && sectionId.Value > 0)
            {
                query = query.Where(s => s.Section_Id == sectionId.Value);
            }

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                var term = searchTerm.Trim().ToLower();
                query = query.Where(s =>
                    (s.First_Name != null && s.First_Name.ToLower().Contains(term)) ||
                    (s.Last_Name != null && s.Last_Name.ToLower().Contains(term)) ||
                    (s.Login != null && s.Login.ToLower().Contains(term)));
            }

            var students = await query
                .OrderBy(s => s.Last_Name)
                .ThenBy(s => s.First_Name)
                .ToListAsync();

            // 3. Projection en DTO + mapping du Grade
            return students.Select(s => new StudentDto
            {
                StudentId = s.Student_Id,
                FullName = $"{s.First_Name} {s.Last_Name}".Trim(),
                Login = s.Login ?? string.Empty,
                BirthDate = s.Birth_Date,
                YearResult = s.Year_Result,
                GradeLetter = s.Year_Result.HasValue
                    ? grades.FirstOrDefault(g => s.Year_Result >= g.Lower_bound && s.Year_Result <= g.Upper_bound)?.Grade1 ?? "-"
                    : "-",
                CourseId = s.Course_Id,
                SectionId = s.Section_Id,
                SectionName = s.Section?.Section_Name ?? "Aucune section"
            }).ToList();
        }

        public async Task<StudentDetailDto?> GetStudentDetailAsync(int studentId)
        {
            var student = await context.Students
                .AsNoTracking()
                .Include(s => s.Section)
                .FirstOrDefaultAsync(s => s.Student_Id == studentId);

            if (student == null)
                return null;

            // Recherche du grade correspondant au résultat
            string gradeLetter = "-";
            if (student.Year_Result.HasValue)
            {
                var grade = await context.Grades
                    .AsNoTracking()
                    .FirstOrDefaultAsync(g => student.Year_Result >= g.Lower_bound && student.Year_Result <= g.Upper_bound);
                gradeLetter = grade?.Grade1.Trim() ?? "-";
            }

            // Jointure manuelle avec Course et Professor (car pas de navigation EF sur Student.Course_Id)
            var courseInfo = await context.Courses
                .AsNoTracking()
                .Include(c => c.Professor)
                .FirstOrDefaultAsync(c => c.Course_id.Trim() == student.Course_Id.Trim());

            return new StudentDetailDto
            {
                StudentId = student.Student_Id,
                FirstName = student.First_Name ?? string.Empty,
                LastName = student.Last_Name ?? string.Empty,
                Login = student.Login ?? string.Empty,
                BirthDate = student.Birth_Date,
                YearResult = student.Year_Result,
                GradeLetter = gradeLetter,
                IsSectionDelegate = student.Section?.Delegate_Id == student.Student_Id,
                SectionId = student.Section_Id,
                SectionName = student.Section?.Section_Name ?? "Aucune section",
                CourseId = student.Course_Id,
                CourseName = courseInfo?.Course_name ?? "Cours inconnu",
                CourseEcts = courseInfo?.Course_ects,
                ProfessorFullName = courseInfo?.Professor != null
                    ? $"{courseInfo.Professor.Professor_name} {courseInfo.Professor.Professor_surname}"
                    : "Non assigné",
                ProfessorEmail = courseInfo?.Professor?.Professor_email ?? string.Empty
            };
        }

        public async Task<List<ProfessorDto>> GetProfessorsAsync()
        {
            var today = DateTime.Today;

            var professors = await context.Professors
                .AsNoTracking()
                .Include(p => p.Section)
                .Include(p => p.Courses)
                .OrderBy(p => p.Professor_surname)
                .ThenBy(p => p.Professor_name)
                .ToListAsync();

            return professors.Select(p =>
            {
                int years = today.Year - p.Professor_hire_date.Year;
                if (p.Professor_hire_date.Date > today.AddYears(-years)) years--;

                return new ProfessorDto
                {
                    ProfessorId = p.Professor_id,
                    FullName = $"{p.Professor_name} {p.Professor_surname}".Trim(),
                    Office = p.Professor_office,
                    Email = p.Professor_email,
                    HireDate = p.Professor_hire_date,
                    SeniorityYears = Math.Max(0, years),
                    Wage = p.Professor_wage,
                    SectionId = p.Section_Id,
                    SectionName = p.Section?.Section_Name ?? "Aucune section",
                    Courses = p.Courses.Select(c => new CourseItemDto
                    {
                        CourseId = c.Course_id.Trim(),
                        CourseName = c.Course_name,
                        CourseEcts = c.Course_ects
                    }).OrderBy(c => c.CourseId).ToList()
                };
            }).ToList();
        }

        public async Task<List<CourseDto>> GetCoursesAsync()
        {
            var courses = await context.Courses
                .AsNoTracking()
                .Include(c => c.Professor)
                    .ThenInclude(p => p.Section)
                .OrderBy(c => c.Course_id)
                .ToListAsync();

            // Calcul des statistiques par cours depuis la table Students
            var studentStats = await context.Students
                .AsNoTracking()
                .GroupBy(s => s.Course_Id.Trim())
                .Select(g => new
                {
                    CourseId = g.Key,
                    Count = g.Count(),
                    AvgResult = g.Any(s => s.Year_Result.HasValue)
                        ? Math.Round(g.Average(s => s.Year_Result!.Value), 2)
                        : (double?)null
                })
                .ToDictionaryAsync(x => x.CourseId);

            return courses.Select(c =>
            {
                var cleanId = c.Course_id.Trim();
                studentStats.TryGetValue(cleanId, out var stats);

                return new CourseDto
                {
                    CourseId = cleanId,
                    CourseName = c.Course_name,
                    CourseEcts = c.Course_ects,
                    ProfessorId = c.Professor_Id,
                    ProfessorFullName = c.Professor != null
                        ? $"{c.Professor.Professor_name} {c.Professor.Professor_surname}".Trim()
                        : "Non assigné",
                    SectionName = c.Professor?.Section?.Section_Name ?? "Aucune section",
                    EnrolledStudentsCount = stats?.Count ?? 0,
                    AverageResult = stats?.AvgResult
                };
            }).ToList();
        }

        public async Task<List<GradeSummaryDto>> GetGradesSummaryAsync()
        {
            var grades = await context.Grades
                .AsNoTracking()
                .OrderByDescending(g => g.Upper_bound)
                .ToListAsync();

            var students = await context.Students
                .AsNoTracking()
                .Where(s => s.Year_Result.HasValue)
                .Select(s => new
                {
                    FullName = (s.First_Name + " " + s.Last_Name).Trim(),
                    Result = s.Year_Result!.Value
                })
                .ToListAsync();

            int totalWithResult = students.Count;

            return grades.Select(g =>
            {
                var matchingStudents = students
                    .Where(s => s.Result >= g.Lower_bound && s.Result <= g.Upper_bound)
                    .OrderBy(s => s.FullName)
                    .Select(s => $"{s.FullName} ({s.Result}/20)")
                    .ToList();

                return new GradeSummaryDto
                {
                    Grade = g.Grade1.Trim(),
                    LowerBound = g.Lower_bound,
                    UpperBound = g.Upper_bound,
                    StudentCount = matchingStudents.Count,
                    Percentage = totalWithResult > 0
                        ? Math.Round((double)matchingStudents.Count / totalWithResult * 100, 1)
                        : 0,
                    StudentNames = matchingStudents
                };
            }).ToList();
        }

    }
}
