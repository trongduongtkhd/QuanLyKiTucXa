using dorm_manager.DTO;
using dorm_manager.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace dorm_manager.Controllers
{
    [Route("api/registration")]
    [ApiController]
    public class RegistrationController : Controller
    {
        private readonly IRegistrationService _registrationService;
        public RegistrationController(IRegistrationService registrationService)
        {
            _registrationService = registrationService;
        }
        //student
        [Authorize(Roles = "Student")]
        [HttpPost]
        public async Task<IActionResult> Create(CreateRegistrationDto dto)
        {
            var studentId = int.Parse(User.FindFirst("studentId").Value);
            await _registrationService.CreateRegistration(studentId, dto);
            return Ok();
        }
        //admin
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(int id)
        {
            try
            {
                var adminId = int.Parse(User.FindFirst("accountsId").Value);

                await _registrationService.Approve(id, adminId);

                return Ok(new
                {
                    message = "Approve successful"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("{id}/reject")]
        public async Task<IActionResult> Reject(int id)
        {
            var adminId = int.Parse(User.FindFirst("accountsId").Value);
            await _registrationService.Reject(id, adminId);
            return Ok();    
        }
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetRegistration(string status)
        {
            var data = await _registrationService.GetByStatus(status);
            return Ok(data);
        }
        [Authorize(Roles = "Student")]
        [HttpGet("my")]
        public async Task<IActionResult> MyRegistrations()
        {
            var studentId =
                int.Parse(User.FindFirst("studentId").Value);

            var data =
                await _registrationService
                    .GetMyRegistrations(studentId);

            return Ok(data);
        }

    }
}
