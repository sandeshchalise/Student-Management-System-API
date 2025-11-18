using System.ComponentModel.DataAnnotations;

namespace StudentManagementAPI.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        public string FirstName { get; set; } = null!;

        [Required]
        public string LastName { get; set; } = null!;

        public DateTime DateOfBirth { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; } = null!;
    }
}
