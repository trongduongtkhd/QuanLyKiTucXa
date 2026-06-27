using dorm_manager.DTO;
using dorm_manager.DTO.Facilities;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class FacilityService : IFacilityService
    {
        private readonly AppDbContext _context;

        public FacilityService(AppDbContext context)
        {
            _context = context;
        }

        //----------------------------------

        public async Task<List<FacilityDto>> GetAll()
        {
            return await _context.Facilities

                .OrderBy(f => f.facilityName)

                .Select(f => new FacilityDto
                {
                    FacilityId = f.facilityId,

                    FacilityName = f.facilityName
                })

                .ToListAsync();
        }

        //----------------------------------

        public async Task Create(CreateFacilityDto dto)
        {
            bool exists = await _context.Facilities

                .AnyAsync(f => f.facilityName == dto.FacilityName);

            if (exists)
                throw new Exception("Facility already exists.");

            _context.Facilities.Add(new Facility
            {
                facilityName = dto.FacilityName
            });

            await _context.SaveChangesAsync();
        }

        //----------------------------------

        public async Task Update(int id, UpdateFacilityDto dto)
        {
            var facility = await _context.Facilities

                .FirstOrDefaultAsync(f => f.facilityId == id);

            if (facility == null)
                throw new Exception("Facility not found.");

            bool duplicated = await _context.Facilities.AnyAsync(f =>

                f.facilityId != id &&

                f.facilityName == dto.FacilityName);

            if (duplicated)
                throw new Exception("Facility already exists.");

            facility.facilityName = dto.FacilityName;

            await _context.SaveChangesAsync();
        }

        //----------------------------------

        public async Task Delete(int id)
        {
            var facility = await _context.Facilities

                .Include(f => f.RoomFacilities)

                .FirstOrDefaultAsync(f => f.facilityId == id);

            if (facility == null)
                throw new Exception("Facility not found.");

            if (facility.RoomFacilities.Any())
                throw new Exception("Facility is being used.");

            _context.Facilities.Remove(facility);

            await _context.SaveChangesAsync();
        }
    }
}
