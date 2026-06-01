using System;
using System.ComponentModel.DataAnnotations;

namespace dorm_manager.DTO
{
    public class PaymentDto
    {
        [Required]
        public int PaymentId { get; set; }

        [Required]
        public decimal Amount { get; set; }

        [Required]
        public string Status { get; set; }

        [Required]
        public DateTime DueDate { get; set; }

        public DateTime? PaidDate { get; set; }
    }
}
