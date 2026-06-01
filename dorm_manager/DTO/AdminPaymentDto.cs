using System;

namespace dorm_manager.DTO
{
    public class AdminPaymentDto
    {
        public int PaymentId { get; set; }

        public string StudentName { get; set; }

        public string RoomNumber { get; set; }

        public decimal Amount { get; set; }

        public string Status { get; set; }

        public DateTime DueDate { get; set; }

        public DateTime? PaidDate { get; set; }
    }
}
