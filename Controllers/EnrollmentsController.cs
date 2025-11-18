using Microsoft.AspNetCore.Mvc;
using StudentManagementAPI.Services.Interfaces;

namespace StudentManagementAPI.Controllers
{
    [ApiController]
    [Route("api/enrollments")]
    public class EnrollmentsController : ControllerBase
    {
        private readonly IEnrollmentService _service;
        public EnrollmentsController(IEnrollmentService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Enroll([FromQuery] int studentId, [FromQuery] int courseId)
        {
            try
            {
                var enrollment = await _service.EnrollStudentAsync(studentId, courseId);
                return Ok(enrollment);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("student/{studentId}")]
        public async Task<IActionResult> GetCoursesForStudent(int studentId)
        {
            var courses = await _service.GetCoursesByStudentIdAsync(studentId);
            return Ok(courses);
        }
    }
}
