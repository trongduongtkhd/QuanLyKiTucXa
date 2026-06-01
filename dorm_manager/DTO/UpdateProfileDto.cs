using System;
using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class UpdateProfileDto
    {
        [Required]
        public string FullName { get; set; }

        [Required]
        public string Email { get; set; }

        public string Gender { get; set; }

        public DateTime? DateOfBirth { get; set; }

        public string PhoneNumber { get; set; }

        public string Major { get; set; }

        public string AcademicYear { get; set; }
    }
}
