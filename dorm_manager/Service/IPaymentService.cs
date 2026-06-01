using dorm_manager.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IPaymentService
    {
        Task<List<PaymentDto>> GetMyPayments(int studentId);

        Task Pay(int paymentId, int studentId);
        Task<List<AdminPaymentDto>> GetAllPayments();
    }
}
