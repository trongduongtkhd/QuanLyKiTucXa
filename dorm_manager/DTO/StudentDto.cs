using System;
using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class StudentDto
    {
        [Required]
        public int StudentId { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string DormName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Major { get; set; }
        public string? AcademicYear { get; set; }
    }

    public class CreateStudentDto
    {
        [Required]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        public string Password { get; set; }
    }

    public class UpdateStudentDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public string Major { get; set; }

        public string AcademicYear { get; set; }
    }
}
