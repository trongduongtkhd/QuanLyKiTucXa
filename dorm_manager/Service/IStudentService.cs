using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Threading.Tasks;
using dorm_manager.DTO;
namespace dorm_manager.Service
{
    public interface IStudentService
    {
        Task<List<StudentDto>> GetAllStudents();
        Task<object> GetStudents(StudentQueryDto q);
        Task AddStudent(CreateStudentDto student);
        Task<StudentDto> DetailStudent(int id);
        Task UpdateStudent(int id, UpdateStudentDto dto);
        Task DeleteStudent(int id);
        Task<StudentDto> GetMyProfile(int studentId);
        Task UpdateMyProfile(
    int studentId,
    UpdateProfileDto dto);
    }
}
