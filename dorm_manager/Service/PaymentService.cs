using dorm_manager.DTO;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class PaymentService : IPaymentService
    {
        private readonly AppDbContext _context;

        public PaymentService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<PaymentDto>> GetMyPayments(int studentId)
        {
            return await _context.Payments
                .Where(p => p.StudentId == studentId)
                .OrderByDescending(p => p.PaymentId)
                .Select(p => new PaymentDto
                {
                    PaymentId = p.PaymentId,
                    Amount = p.Amount,
                    Status = p.Status,
                    DueDate = p.DueDate,
                    PaidDate = p.PaidDate
                })
                .ToListAsync();
        }
        public async Task Pay(int paymentId, int studentId)
        {
            var payment = await _context.Payments
                .FirstOrDefaultAsync(p =>
                    p.PaymentId == paymentId &&
                    p.StudentId == studentId);

            if (payment == null)
                throw new Exception("Payment not found");

            if (payment.Status == "PAID")
                throw new Exception("Payment already paid");

            payment.Status = "PAID";

            payment.PaidDate = DateTime.Now;

            await _context.SaveChangesAsync();
        }
        public async Task<List<AdminPaymentDto>>
            GetAllPayments()
        {
            return await _context.Payments
                .Include(p => p.Student)
                .ThenInclude(s => s.Room)
                .Select(p => new AdminPaymentDto
                {
                    PaymentId = p.PaymentId,

                    StudentName = p.Student.FullName,

                    RoomNumber = p.Student.Room.RoomNumber,

                    Amount = p.Amount,

                    Status = p.Status,

                    DueDate = p.DueDate,

                    PaidDate = p.PaidDate
                })
                .ToListAsync();
        }
    }
}