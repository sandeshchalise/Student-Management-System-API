using StudentManagementAPI.Models;

namespace StudentManagementAPI.Services.Interfaces
{
    public interface IEnrollmentService
    {
        Task<Enrollment> EnrollStudentAsync(int studentId, int courseId);
        Task<List<Course>> GetCoursesByStudentIdAsync(int studentId);
    }
}
