using dorm_manager.DTO;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
namespace dorm_manager.Service
{
    public interface IDormService
    {
        Task<List<DormDto>> GetAll();
        Task<DormDto> DetailDorm(int id);
        Task<List<RoomDto>> GetRoomByDormId(int roomId);
    }
}
