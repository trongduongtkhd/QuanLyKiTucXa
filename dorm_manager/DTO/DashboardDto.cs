namespace dorm_manager.DTO
{
    public class DashboardDto
    {
        public int TotalStudents { get; set; }

        public int TotalRooms { get; set; }

        public int AvailableRooms { get; set; }

        public int PendingRegistrations { get; set; }

        public int PendingPayments { get; set; }

        public decimal TotalRevenue { get; set; }
    }
}
