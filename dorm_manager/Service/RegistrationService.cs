using dorm_manager.DTO;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class RegistrationService : IRegistrationService
    {
        private readonly AppDbContext _appDbContext;
        public RegistrationService(AppDbContext appDbContext)
        {
            _appDbContext = appDbContext;
        }

        //admin
        public async Task Approve(int registrationId, int adminId)
        {
            using var transaction = await _appDbContext.Database.BeginTransactionAsync();
            try
            {
                var reg = await _appDbContext.Registrations
                    .FirstOrDefaultAsync(x => x.RegistrationId == registrationId);
                if (reg == null)
                    throw new Exception("Khong tim thay don");

                if (reg.Status != "PENDING")
                    throw new Exception("khong hop le");
                var room = await _appDbContext.Rooms
                    .FromSqlRaw("SELECT * FROM Rooms WITH (UPDLOCK, ROWLOCK) WHERE room_id = {0}", reg.RoomId)
                    .FirstOrDefaultAsync();
                var currentOccupancy = await _appDbContext.Students

                      .CountAsync(s => s.RoomId == room.RoomId);

                if (currentOccupancy >= room.Capacity)
                {
                    throw new Exception("Phong da day");
                }
                var student = await _appDbContext.Students
                    .FirstOrDefaultAsync(x => x.StudentId == reg.StudentId);
                if (student.RoomId != null)
                    throw new Exception("sinh vien da co phong");
                student.RoomId = room.RoomId;
                reg.Status = "APPROVED";
                reg.ApprovedBy = adminId;
                reg.ApprovedDate = DateTime.Now;
                _appDbContext.Payments.Add(new Payment
                {
                    StudentId = student.StudentId,

                    Amount = room.Price,

                    DueDate = DateTime.Now.AddDays(30),

                    Status = "PENDING"
                });
                _appDbContext.Notifications.Add(new Notifications
                {
                    StudentId = student.StudentId,
                    Message = "Dang ky phong da duoc duyet",
                    IsRead = false,
                    CreatedAt = DateTime.Now,
                });
                await _appDbContext.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;  
            }
        }



        public async Task<List<RegistrationsDto>> GetByStatus(string status)
        {
            return await _appDbContext.Registrations
                .Include(x => x.Student)
                .Include(x => x.Room)
                .Where(x => x.Status == status)
                .Select(x => new RegistrationsDto
                {
                    RegistrationId = x.RegistrationId,
                    StudentName = x.Student.FullName,
                    RoomNumber = x.Room.RoomNumber,
                    Status = x.Status,
                })
                .ToListAsync();
        }

        public async Task Reject(int registrationId, int adminId)
        {
            var reg = await _appDbContext.Registrations.FindAsync(registrationId);
            //if (reg.Status != "PENDING")
            //    throw new Exception("don khong hop le");
            if (reg == null)
                throw new Exception("khong tim thay don");
            reg.Status = "REJECTED";
            reg.ApprovedBy = adminId;
            reg.ApprovedDate = DateTime.Now;
            _appDbContext.Notifications.Add(new Notifications
            {
                StudentId = reg.StudentId,
                Message = "dang ky phong bi tu choi",
                IsRead = false,
                CreatedAt = DateTime.Now
            });
            await _appDbContext.SaveChangesAsync();

        }

        //student
        public async Task CreateRegistration(int studentId, CreateRegistrationDto dto)
        {           
            var student = await _appDbContext.Students.FindAsync(studentId);
            if (student.RoomId != null)
                throw new System.Exception("Da co phong");
            var exist = await _appDbContext.Registrations
                .AnyAsync(x => x.StudentId == studentId && x.Status == "PENDING");
            if (exist)
                throw new System.Exception("Da co don dang cho");
            var reg = new Registrations
            {
                StudentId = studentId,
                RoomId = dto.roomId,
                Status = "PENDING",
                RegistrationDate = DateTime.Now,
            };
            _appDbContext.Registrations.Add(reg);
            await _appDbContext.SaveChangesAsync();

        }
        public async Task<List<RegistrationsDto>>
    GetMyRegistrations(int studentId)
        {
            return await _appDbContext.Registrations
                .Include(r => r.Room)
                .Where(r => r.StudentId == studentId)
                .OrderByDescending(r => r.RegistrationDate)
                .Select(r => new RegistrationsDto
                {
                    RegistrationId = r.RegistrationId,
                    RoomNumber = r.Room.RoomNumber,
                    Status = r.Status,
                    StudentName = ""
                })
                .ToListAsync();
        }
    }
}
