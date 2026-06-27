using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Security.Principal;

namespace dorm_manager.Entity
{
    public class Student
    {
        [Key]
        [Column("student_id")]
        public int StudentId { get; set; }
        [Column("full_name")]
        public string FullName { get; set; }
        [Column("email")]
        public string Email { get; set; }
        [Column("room_id")]
        public int? RoomId { get; set; }
        [Column("date_of_birth")]
        public DateTime? DateOfBirth { get; set; }
        [Column("gender")]
        public string Gender { get; set; }
        [Column("phone")]
        public string PhoneNumber { get; set; }
        [Column("major")]
        public string Major { get; set; }
        [Column("academic_year")]
        public string AcademicYear { get; set; }
        public Room Room { get; set; }
        public Accounts Account { get; set; }

        public ICollection<Payment> Payments { get; set; }
    }
}
