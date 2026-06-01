using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace dorm_manager.Entity
{
    public class Accounts
    {
        [Key]
        [Column("account_id")]
        public int Id { get; set; }

        [Column("username")]
        public string Username { get; set; }

        [Column("password")]
        public string Password { get; set; }

        [Column("role")]
        public string Role { get; set; }

        [Column("student_id")]
        public int? StudentId { get; set; }

        public Student Student { get; set; }
    }
}
