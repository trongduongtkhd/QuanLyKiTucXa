using dorm_manager.Entity;
using dorm_manager.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace dorm_manager.Controllers
{
    [ApiController]
    [Route("api/Notifications")]
    public class NotificationsController : Controller
    {
        private readonly INotificationsService _notificationsService;
        public NotificationsController(INotificationsService notificationsService)
        {
            _notificationsService = notificationsService;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetMyNotifications()
        {
            var studentIdClaim = User.FindFirst("studentId");

            if (studentIdClaim == null)
                return Unauthorized("Không tìm thấy studentId");

            int studentId = int.Parse(studentIdClaim.Value);

            var data = await _notificationsService.GetNotificationsForStudent(studentId);

            return Ok(data);
        }
    }
}




