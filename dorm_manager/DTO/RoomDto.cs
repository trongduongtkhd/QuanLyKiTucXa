using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class RoomDto
    {
        [Required]
        public int RoomId { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string DormName { get; set; }
        [Required]
        public int Capacity { get; set; }
        [Required]
        public int CurrentOccupancy { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public List<string> Facilities { get; set; }
        [Required]
        public decimal Price { get; set; }
    }

    public class RoomDetailDto
    {
        [Required]
        public int RoomId { get; set; }
        [Required]
        public string RoomNumber { get; set; }
        [Required]
        public string DormName { get; set; }
        [Required]
        public int Capacity { get; set; }
        [Required]
        public int CurrentOccupancy { get; set; }
        [Required]
        public string Status { get; set; }
        [Required]
        public List<string> Facilities { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public List<RoommateDto> Roommates { get; set; }
    }

    public class RoommateDto
    {
        [Required]
        public int StudentId { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required]
        public string Gender { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Major { get; set; }
        [Required]
        public string AcademicYear { get; set; }


    }
}
