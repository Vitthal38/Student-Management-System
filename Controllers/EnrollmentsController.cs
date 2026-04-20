using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EduTrackAPI.Data;
using EduTrackAPI.Models;

namespace EduTrackAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EnrollmentsController(AppDbContext context)
        {
            _context = context;
        }

        // GET /api/enrollments  — returns joined student + course data
        [HttpGet]
        public async Task<IActionResult> GetEnrollments()
        {
            var enrollments = await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .Select(e => new
                {
                    e.Id,
                    StudentId   = e.StudentId,
                    StudentName = e.Student!.Name,
                    CourseId    = e.CourseId,
                    CourseName  = e.Course!.Name,
                    Category    = e.Course.Category
                })
                .ToListAsync();

            return Ok(enrollments);
        }

        // POST /api/enrollments
        [HttpPost]
        public async Task<IActionResult> AddEnrollment([FromBody] Enrollment enrollment)
        {
            // Check for duplicate
            bool exists = await _context.Enrollments
                .AnyAsync(e => e.StudentId == enrollment.StudentId
                            && e.CourseId  == enrollment.CourseId);

            if (exists)
                return BadRequest("Student is already enrolled in this course.");

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return Ok(enrollment);
        }

        // DELETE /api/enrollments/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEnrollment(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);
            if (enrollment == null) return NotFound();

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
