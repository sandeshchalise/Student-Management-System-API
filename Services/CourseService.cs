using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Services
{
    public class CourseService : ICourseService
    {
        private readonly AppDbContext _context;
        public CourseService(AppDbContext context) => _context = context;

        public async Task<List<Course>> GetAllAsync() => await _context.Courses.ToListAsync();

        public async Task<Course?> GetByIdAsync(int id) => await _context.Courses.FindAsync(id);

        public async Task<Course> AddAsync(Course course)
        {
            _context.Courses.Add(course);
            await _context.SaveChangesAsync();
            return course;
        }

        public async Task<bool> UpdateAsync(int id, Course updatedCourse)
        {
            var existing = await _context.Courses.FindAsync(id);
            if (existing == null) return false;

            existing.Name = updatedCourse.Name;
            existing.Description = updatedCourse.Description;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Courses.FindAsync(id);
            if (existing == null) return false;

            _context.Courses.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
