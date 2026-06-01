using dorm_manager.DTO;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class NotificationsService : INotificationsService
    {
        private readonly AppDbContext _context;
        public NotificationsService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<NotificationsDto>> GetNotificationsForStudent(int studentId)
        {
            return await _context.Notifications
                .Where(n => n.StudentId == studentId)
                .OrderByDescending(n => n.CreatedAt)
                .Select(n => new NotificationsDto
                {
                    Id = n.NotificationId,
                    Message = n.Message,
                    IsRead = n.IsRead,
                    Date = n.CreatedAt.ToString("yyyy-MM-dd HH:mm:ss")
                })
                .ToListAsync();
        }
    }
}
