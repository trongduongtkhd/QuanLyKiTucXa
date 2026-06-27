using dorm_manager.DTO;
using dorm_manager.DTO.Dorms;
using dorm_manager.Service;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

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
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateDorm(CreateDormDto dto) 
        {
            await _dormService.Create(dto);
            return Ok(); 
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")] 
        public async Task<IActionResult> UpdateDorm(int id, UpdateDormDto dto) 
        {
            await _dormService.Update(id, dto);
            return Ok(); 
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteDorm(int id) 
        { 
            await _dormService.Delete(id); 
            return Ok(); 
        }
    }
}
