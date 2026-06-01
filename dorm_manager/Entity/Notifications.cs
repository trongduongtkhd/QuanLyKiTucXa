using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dorm_manager.Entity
{
    public class Notifications
    {
        [Key]
        [Column("notification_id")]
        public int NotificationId { get; set; }
        [Column("student_id")]
        public int StudentId { get; set; }
        [Column("message")]
        public string Message { get; set; }
        [Column("is_read")]
        public bool IsRead { get; set; }
        [Column("created_at")]
        public DateTime CreatedAt { get; set; }
    }
}
