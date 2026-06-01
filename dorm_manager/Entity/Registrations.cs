using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dorm_manager.Entity
{
    public class Registrations
    {
        [Key]
        [Column ("registration_id")]
        public int RegistrationId { get; set; }
        [Column ("student_id")]
        public int StudentId { get; set; }
        [Column("room_id")]
        public int RoomId { get; set; }
        [Column("request_date")]

        public DateTime RegistrationDate { get; set; }
        [Column("approved_by")]
        public int? ApprovedBy { get; set; }
        [Column("approved_date")]
        public DateTime? ApprovedDate { get; set; }
        [Column("status")]
        public string Status { get; set; }
        public Student Student { get; set; }
        public Room Room { get; set; }

    }
}
