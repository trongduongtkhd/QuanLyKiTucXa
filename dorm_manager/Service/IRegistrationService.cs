using dorm_manager.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IRegistrationService
    {
        Task CreateRegistration(int studentId, CreateRegistrationDto dto);
        Task Approve(int registrationId, int adminId);
        Task Reject(int registrationId, int adminId);
        Task<List<RegistrationsDto>> GetByStatus(string status);
        Task<List<RegistrationsDto>> GetMyRegistrations(int studentId);

    }
}
