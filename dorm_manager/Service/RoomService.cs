using dorm_manager.DTO;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class RoomService : IRoomService
    {
        private readonly AppDbContext _context;
        public RoomService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<RoomDto>> GetAllRoom()
        {
            var rooms = await _context.Rooms
                .Include(r => r.Dormitories)
                .Select(r => new RoomDto
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    Status = r.Status,
                    Capacity = r.Capacity,
                    CurrentOccupancy = r.CurrentOccupancy,
                    DormName = r.Dormitories.DormName,
                    Price = r.Price
                }).ToListAsync();
            return rooms;
        }

        public async Task<List<StudentDto>> GetStudentByRoomId(int roomId)
        {
            var student = await _context.Students
                .Include(s => s.Room)
                .ThenInclude(r => r.Dormitories)
                .Where(s => s.RoomId == roomId)
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Email = s.Email,
                    DormName = s.Room.Dormitories.DormName,
                    RoomNumber = s.Room.RoomNumber
                }).ToListAsync();
            return student;
        }

        public async Task<RoomDetailDto> GetRoomById(int id)
        {
            var room = await _context.Rooms
                .Include(r => r.Dormitories)
                .Include(r => r.RoomFacilities)
                    .ThenInclude(rf => rf.Facility)
                .Include(r => r.Students)
                .FirstOrDefaultAsync(r => r.RoomId == id);

            if (room == null)
                return null;

            return new RoomDetailDto
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                DormName = room.Dormitories.DormName,
                Capacity = room.Capacity,
                CurrentOccupancy = room.CurrentOccupancy,
                Status = room.Status,
                Price = room.Price,

                Facilities = room.RoomFacilities
                    .Select(rf => rf.Facility.facilityName)
                    .ToList(),

                Roommates = room.Students
                    .Select(s => new RoommateDto
                    {
                        StudentId = s.StudentId,
                        FullName = s.FullName,
                        Email = s.Email,
                        Major = s.Major
                    })
                    .ToList()
            };
        }

        public async Task<RoomDetailDto?> GetRoomByStudentId(int studentId)
        {
            var student = await _context.Students
                .Include(s => s.Room)
                .ThenInclude(r => r.RoomFacilities)
                .ThenInclude(rf => rf.Facility)
                .Include(s => s.Room)
                .ThenInclude(r => r.Dormitories)
                .Include(s => s.Room)
                .ThenInclude(r => r.Students)
                .FirstOrDefaultAsync(s => s.StudentId == studentId);

            if(student == null)
                throw new System.Exception("Student not found");
            if (student.Room == null)
                return null;
            var room = student.Room;
            return new RoomDetailDto
            {
                RoomId = room.RoomId,
                RoomNumber = room.RoomNumber,
                DormName = room.Dormitories?.DormName,
                Capacity = room.Capacity,
                CurrentOccupancy = room.CurrentOccupancy,
                Status = room.Status,
                Price = room.Price,
                Facilities = room.RoomFacilities
                    .Select(rf => rf.Facility.facilityName)
                    .ToList(),
                Roommates = room.Students
                    .Where(s => s.StudentId != studentId)
                    .Select(s => new RoommateDto
                    {
                        StudentId = s.StudentId,
                        FullName = s.FullName,
                        Email = s.Email,
                        DateOfBirth = s.DateOfBirth,
                        Gender = s.Gender,
                        PhoneNumber = s.PhoneNumber,
                        Major = s.Major,
                        AcademicYear = s.AcademicYear
                    })
                    .ToList()
            };
        }
    }
}
