using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduTrackAPI.Data;
using EduTrackAPI.Models;

namespace EduTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/courses
        [HttpGet]
        public async Task<IActionResult> GetCourses()
        {
            var courses = await _context.Courses
                .Include(c => c.Enrollments)
                .Select(c => new
                {
                    c.Id,
                    c.Name,
                    c.Duration,
                    c.Category,
                    c.Seats,
                    EnrolledCount = c.Enrollments.Count
                })
                .ToListAsync();

            return Ok(courses);
        }

        // POST /api/courses
        [HttpPost]
        public async Task<IActionResult> AddCourse([FromBody] Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return Ok(course);
        }

        // DELETE /api/courses/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();

            // Also remove related enrollments
            var enrollments = _context.Enrollments.Where(e => e.CourseId == id);
            _context.Enrollments.RemoveRange(enrollments);

            _context.Courses.Remove(course);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
