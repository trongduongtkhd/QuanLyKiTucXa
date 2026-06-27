using dorm_manager.DTO;
using dorm_manager.DTO.Facilities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IFacilityService
    {
        Task<List<FacilityDto>> GetAll();
        Task Create(CreateFacilityDto dto);

        Task Update(int id, UpdateFacilityDto dto);

        Task Delete(int id);
    }
}
