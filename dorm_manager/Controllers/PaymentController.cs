using dorm_manager.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dorm_manager.Controllers
{
    [ApiController]
    [Route("api/payment")]
    public class PaymentController : Controller
    {
        private readonly IPaymentService _paymentService;

        public PaymentController(IPaymentService paymentService)
        {
            _paymentService = paymentService;
        }

        [Authorize(Roles = "Student")]
        [HttpGet("my")]
        public async Task<IActionResult> GetMyPayments()
        {
            var studentId =
                int.Parse(User.FindFirst("studentId").Value);

            var data =
                await _paymentService.GetMyPayments(studentId);

            return Ok(data);
        }

        [Authorize(Roles = "Student")]
        [HttpPost("{id}/pay")]
        public async Task<IActionResult> Pay(int id)
        {
            var studentId =
                int.Parse(User.FindFirst("studentId").Value);

            await _paymentService.Pay(id, studentId);

            return Ok("Payment successful");
        }

        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data =
                await _paymentService.GetAllPayments();

            return Ok(data);
        }
    }
}