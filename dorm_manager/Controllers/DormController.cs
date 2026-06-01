using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;
using dorm_manager.DTO;
using dorm_manager.Service;

namespace dorm_manager.Controllers
{
    [ApiController]
    [Route("api/Dorm")]
    public class DormController : Controller
    {
        private readonly IDormService _dormService;
        public DormController(IDormService dormService)
        {
            _dormService = dormService;
        }
        [Authorize]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var dorm = await _dormService.GetAll();
            return Ok(dorm);
        }
        [Authorize]
        [HttpGet("{id}")]
        public async Task<IActionResult> DetailDorm(int id)
        {
            var student = await _dormService.DetailDorm(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [Authorize]
        [HttpGet("{id}/rooms")]
        public async Task<IActionResult> GetRoomByDormId(int id)
        {
            var students = await _dormService.GetRoomByDormId(id);
            return Ok(students);
        }
    }
}
