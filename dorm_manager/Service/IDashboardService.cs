using dorm_manager.DTO;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetStatistics();
    }
}
