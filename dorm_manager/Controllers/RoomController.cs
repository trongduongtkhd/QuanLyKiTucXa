using dorm_manager.DTO;
using dorm_manager.DTO.Rooms;
using dorm_manager.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;


namespace dorm_manager.Controllers
{
    [ApiController]
    [Route("api/room")]
    public class RoomController: Controller
    {
        private readonly IRoomService _roomService;
        public RoomController(IRoomService roomService)
        {
            _roomService = roomService;
        }
        [Authorize(Roles = "Admin,Student")]
        [HttpGet]
        public async Task<IActionResult> GetAllRoom()
        {
            var rooms = await _roomService.GetAllRoom();
                return Ok(rooms);
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetRoomById(int id)
        {
            var room = await _roomService.GetRoomById(id);
                return Ok(room);
        }
        [Authorize]
        [HttpGet("my_room")]
        public async Task<IActionResult> GetRoomByStudentId()
        {
            var studentId = int.Parse(User.FindFirst("studentId").Value);
            var room = await _roomService.GetRoomByStudentId(studentId);
            if(room == null)
                return Ok(null);
            return Ok(room);
        }
        [Authorize(Roles = "Admin")]
        [HttpGet("{id}/students")]
        public async Task<IActionResult> GetStudentByRoomId(int id)
        {
            var student = await _roomService.GetStudentByRoomId(id);
            return Ok(student);
        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateRoom(CreateRoomDto dto)
        {
            await _roomService.CreateRoom(dto);

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateRoom(int id, UpdateRoomDto dto)
        {
            await _roomService.UpdateRoom(id, dto);

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteRoom(int id)
        {
            await _roomService.DeleteRoom(id);

            return Ok();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}/edit")]
        public async Task<IActionResult> GetRoomForEdit(int id)
        {
            var room =
                await _roomService.GetRoomForEdit(id);

            return Ok(room);
        }
    }
}
