using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly AppDbContext _context;
        public EnrollmentService(AppDbContext context) => _context = context;

        public async Task<Enrollment> EnrollStudentAsync(int studentId, int courseId)
        {
            // Basic validation - ensure student and course exist
            var student = await _context.Students.FindAsync(studentId);
            var course = await _context.Courses.FindAsync(courseId);

            if (student == null) throw new ArgumentException($"Student {studentId} not found");
            if (course == null) throw new ArgumentException($"Course {courseId} not found");

            var enrollment = new Enrollment
            {
                StudentId = studentId,
                CourseId = courseId,
                EnrollmentDate = DateTime.UtcNow
            };

            _context.Enrollments.Add(enrollment);
            await _context.SaveChangesAsync();
            return enrollment;
        }

        public async Task<List<Course>> GetCoursesByStudentIdAsync(int studentId)
        {
            return await _context.Enrollments
                .Where(e => e.StudentId == studentId)
                .Include(e => e.Course)
                .Select(e => e.Course!)
                .ToListAsync();
        }
    }
}
