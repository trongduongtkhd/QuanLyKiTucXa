using dorm_manager.DTO;
using dorm_manager.Entity;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IRoomService
    {
        Task<List<RoomDto>> GetAllRoom();
        Task<RoomDetailDto> GetRoomById(int roomId);
        Task<List<StudentDto>> GetStudentByRoomId(int roomId);
        Task<RoomDetailDto?> GetRoomByStudentId(int studentId);
    }
}   
