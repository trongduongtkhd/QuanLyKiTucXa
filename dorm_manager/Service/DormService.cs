using dorm_manager.DTO;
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
                    ImageUrl = s.ImageUrl,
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
            var room = await _context.Rooms
                .Where(r => r.DormitoryId == dormitoryId)
                .Select(r => new RoomDto
                {
                    RoomId = r.RoomId,
                    RoomNumber = r.RoomNumber,
                    Status = r.Status,
                    Capacity = r.Capacity,
                    CurrentOccupancy = r.CurrentOccupancy
                })
                .ToListAsync();
            return room;
        }
    }
}
