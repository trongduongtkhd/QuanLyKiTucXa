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
    [Route("api/students")]
    public class StudentController : Controller
    {
        private readonly IStudentService _studentService;
        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }
        //[Authorize(Roles = "Admin")]
        //[HttpGet]
        //public async Task<IActionResult> GetAllStudents()
        //{
        //    var students = await _studentService.GetAllStudents();
        //    return Ok(students);
        //}
        [Authorize(Roles = "Admin")]
        [HttpGet]
        public async Task<IActionResult> GetStudents([FromQuery] StudentQueryDto q)
        {
            var students = await _studentService.GetStudents(q);
            return Ok(students);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> DetailStudent(int id)
        {
            var student = await _studentService.DetailStudent(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto dto)
        {
            await _studentService.UpdateStudent(id, dto);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            await _studentService.DeleteStudent(id);
            return NoContent();
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
        {
            await _studentService.AddStudent(dto);
            return Ok();
        }
        [Authorize]
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var studentId = User.FindFirst("studentId")?.Value;

            if (studentId == null)
                return Unauthorized();

            var result = await _studentService.GetMyProfile(int.Parse(studentId));

            return Ok(result);
        }
        [Authorize]
        [HttpPut("profile")]
        public async Task<IActionResult> UpdateProfile(
    UpdateProfileDto dto)
        {
            var studentId =
                User.FindFirst("studentId")?.Value;

            if (studentId == null)
                return Unauthorized();

            await _studentService.UpdateMyProfile(
                int.Parse(studentId),
                dto);

            return NoContent();
        }
    }
}
