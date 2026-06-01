using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace dorm_manager.Entity
{
    public class Payment
    {
        [Key]
        [Column("payment_id")]
        public int PaymentId { get; set; }

        [Column("student_id")]
        public int StudentId { get; set; }

        [Column("amount")]
        public decimal Amount { get; set; }

        [Column("due_date")]
        public DateTime DueDate { get; set; }

        [Column("paid_date")]
        public DateTime? PaidDate { get; set; }

        [Column("status")]
        public string Status { get; set; }

        // Navigation Property
        public Student Student { get; set; }
    }
}