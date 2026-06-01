using dorm_manager.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface INotificationsService
    {
        Task<List<NotificationsDto>> GetNotificationsForStudent(int studentId);
    }
}
