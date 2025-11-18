using Microsoft.EntityFrameworkCore;
using StudentManagementAPI.Data;
using StudentManagementAPI.Models;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Services
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        public StudentService(AppDbContext context) => _context = context;

        public async Task<List<Student>> GetAllAsync() => await _context.Students.ToListAsync();

        public async Task<Student?> GetByIdAsync(int id) => await _context.Students.FindAsync(id);

        public async Task<Student> AddAsync(Student student)
        {
            _context.Students.Add(student);
            await _context.SaveChangesAsync();
            return student;
        }

        public async Task<bool> UpdateAsync(int id, Student updatedStudent)
        {
            var existing = await _context.Students.FindAsync(id);
            if (existing == null) return false;

            existing.FirstName = updatedStudent.FirstName;
            existing.LastName = updatedStudent.LastName;
            existing.DateOfBirth = updatedStudent.DateOfBirth;
            existing.Email = updatedStudent.Email;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.Students.FindAsync(id);
            if (existing == null) return false;

            _context.Students.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
