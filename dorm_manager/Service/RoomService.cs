using dorm_manager.DTO;
using dorm_manager.DTO.Rooms;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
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
                    Capacity = r.Capacity,
                    CurrentOccupancy = r.Students.Count(),
                    DormName = r.Dormitories.DormName,
                    Status = r.Status,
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
                CurrentOccupancy = room.Students.Count,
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
                CurrentOccupancy = room.Students.Count,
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
        public async Task CreateRoom(CreateRoomDto dto)
        {
            // 1. Kiểm tra Dorm có tồn tại không
            var dormExists = await _context.Dormitories
                .AnyAsync(d => d.DormId == dto.DormitoryId);

            if (!dormExists)
                throw new Exception("Dormitory not found");

            // 2. Kiểm tra Room Number bị trùng trong Dorm
            var roomExists = await _context.Rooms.AnyAsync(r =>
                r.DormitoryId == dto.DormitoryId &&
                r.RoomNumber == dto.RoomNumber);

            if (roomExists)
                throw new Exception("Room number already exists");

            // 3. Tạo Room
            var room = new Room
            {
                RoomNumber = dto.RoomNumber,
                DormitoryId = dto.DormitoryId,
                Capacity = dto.Capacity,
                Price = dto.Price,

                CurrentOccupancy = 0,

                Status = "AVAILABLE"
            };

            _context.Rooms.Add(room);
            //----------------------------------
            // 5. Save Facilities
            //----------------------------------
            await _context.SaveChangesAsync();
            foreach (var facilityId in dto.FacilityIds)
            {
                _context.RoomFacilities.Add(new RoomFacility
                {
                    roomId = room.RoomId,
                    facilityId = facilityId
                });
            }
            await _context.SaveChangesAsync();
        }
        public async Task UpdateRoom(int id, UpdateRoomDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                //----------------------------------
                // 1. Tìm Room
                //----------------------------------

                var room = await _context.Rooms
                    .Include(r => r.RoomFacilities)
                    .FirstOrDefaultAsync(r => r.RoomId == id);

                if (room == null)
                    throw new Exception("Room not found");

                //----------------------------------
                // 2. Kiểm tra Dorm
                //----------------------------------

                bool dormExists =
                    await _context.Dormitories
                    .AnyAsync(d => d.DormId == dto.DormitoryId);

                if (!dormExists)
                    throw new Exception("Dormitory not found");

                //----------------------------------
                // 3. Check Room Number
                //----------------------------------

                bool duplicated =
                    await _context.Rooms.AnyAsync(r =>

                        r.RoomId != id &&

                        r.DormitoryId == dto.DormitoryId &&

                        r.RoomNumber == dto.RoomNumber);

                if (duplicated)
                    throw new Exception("Room number already exists");

                //----------------------------------
                // 4. Update Room
                //----------------------------------

                room.RoomNumber = dto.RoomNumber;

                room.DormitoryId = dto.DormitoryId;

                room.Capacity = dto.Capacity;

                room.Price = dto.Price;

                room.Status =
                    room.CurrentOccupancy >= room.Capacity
                    ? "FULL"
                    : "AVAILABLE";

                //----------------------------------
                // 5. Update Facilities
                //----------------------------------

                _context.RoomFacilities.RemoveRange(
                    room.RoomFacilities);

                if (dto.FacilityIds != null)
                {
                    foreach (var facilityId in dto.FacilityIds)
                    {
                        _context.RoomFacilities.Add(new RoomFacility
                        {
                            roomId = room.RoomId,
                            facilityId = facilityId
                        });
                    }
                }

                //----------------------------------
                // 6. Save
                //----------------------------------

                await _context.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }
        public async Task DeleteRoom(int roomId)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                // 1. Tìm Room
                var room = await _context.Rooms
                .Include(r => r.Students)
                .Include(r => r.RoomFacilities)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

                if (room == null)
                    throw new Exception("Room not found");

                // 2. Kiểm tra còn sinh viên không
                if (room.Students.Any())
                    throw new Exception("Cannot delete room because students are staying.");

                // 3. Kiểm tra Registration Pending
                bool hasPendingRegistration =
                    await _context.Registrations.AnyAsync(r =>
                        r.RoomId == roomId &&
                        r.Status == "PENDING");

                if (hasPendingRegistration)
                    throw new Exception("Cannot delete room because there are pending registrations.");

                // 4. Xóa RoomFacility
                _context.RoomFacilities.RemoveRange(room.RoomFacilities);

                // 5. Xóa Room
                _context.Rooms.Remove(room);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

            }
            catch
            {
                await transaction.RollbackAsync();

                throw;
            }
        }
        public async Task<RoomEditDto> GetRoomForEdit(int roomId)
        {
            var room = await _context.Rooms
                .Include(r => r.RoomFacilities)
                .FirstOrDefaultAsync(r => r.RoomId == roomId);

            if (room == null)
                throw new Exception("Room not found");

            return new RoomEditDto
            {
                RoomId = room.RoomId,

                RoomNumber = room.RoomNumber,

                DormitoryId = room.DormitoryId,

                Capacity = room.Capacity,

                Price = room.Price,

                FacilityIds = room.RoomFacilities
                    .Select(rf => rf.facilityId)
                    .ToList()
            };
        }
    }
}
