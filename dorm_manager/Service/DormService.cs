using dorm_manager.DTO;
using dorm_manager.DTO.Dorms;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class DormService : IDormService
    {
        private readonly AppDbContext _context;
        public DormService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<DormDto>> GetAll()
        {
            var dorm = await _context.Dormitories   
                .Select(s => new  DormDto
                {
                    DormId = s.DormId,
                    DormName = s.DormName,
                 
                }).ToListAsync();
            return dorm;
        }

        public async Task<DormDto> DetailDorm(int id)
        {
            var dorm = await _context.Dormitories
                .Where(d => d.DormId == id)
                .Select(d => new DormDto
                {
                    DormId = d.DormId,
                    DormName = d.DormName,

                })
                .FirstOrDefaultAsync();
            if (dorm == null)
                throw new Exception("Dorm not found");
            return dorm;
        }

        public async Task<List<RoomDto>> GetRoomByDormId(int dormitoryId)
        {
            var rooms = await _context.Rooms
                .Include(r => r.Dormitories)
                .Include(r => r.RoomFacilities)
                    .ThenInclude(rf => rf.Facility)
                .Include(r => r.Students)
                .Where(r => r.DormitoryId == dormitoryId)
                .Select(r => new RoomDto
                {
                    RoomId = r.RoomId,

                    RoomNumber = r.RoomNumber,

                    DormName = r.Dormitories.DormName,

                    Capacity = r.Capacity,

                    CurrentOccupancy = r.Students.Count(),

                    Price = r.Price,

                    Facilities = r.RoomFacilities
                        .Select(rf => rf.Facility.facilityName)
                        .ToList()
                })
                .ToListAsync();

            return rooms;
        }
        public async Task Create(CreateDormDto dto)
        {
            var dorm = new Dormitories
            {
                DormName = dto.DormName
            };

            _context.Dormitories.Add(dorm);

            await _context.SaveChangesAsync();
        }
        public async Task Update(int id, UpdateDormDto dto)
        {
            var dorm = await _context.Dormitories.FindAsync(id);

            if (dorm == null)
                throw new Exception("Dorm not found");

            dorm.DormName = dto.DormName;

            await _context.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var dorm = await _context.Dormitories
                .Include(d => d.Rooms)
                .FirstOrDefaultAsync(d => d.DormId == id);

            if (dorm == null)
                throw new Exception("Dorm not found");

            if (dorm.Rooms.Any())
                throw new Exception("Cannot delete dorm because it still contains rooms.");

            _context.Dormitories.Remove(dorm);

            await _context.SaveChangesAsync();
        }
    }
}
