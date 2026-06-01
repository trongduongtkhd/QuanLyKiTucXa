using dorm_manager.DTO;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardDto> GetStatistics()
        {
            return new DashboardDto
            {
                TotalStudents =
                    await _context.Students.CountAsync(),

                TotalRooms =
                    await _context.Rooms.CountAsync(),

                AvailableRooms =
                    await _context.Rooms
                        .CountAsync(r =>
                            r.Status == "AVAILABLE"),

                PendingRegistrations =
                    await _context.Registrations
                        .CountAsync(r =>
                            r.Status == "PENDING"),

                PendingPayments =
                    await _context.Payments
                        .CountAsync(p =>
                            p.Status == "PENDING"),

                TotalRevenue =
                    await _context.Payments
                        .Where(p => p.Status == "PAID")
                        .SumAsync(p => p.Amount)
            };
        }
    }
}