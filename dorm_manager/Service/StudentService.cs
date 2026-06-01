using dorm_manager.DTO;
using dorm_manager.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
namespace dorm_manager.Service
{
    public class StudentService : IStudentService
    {
        private readonly AppDbContext _context;
        private readonly IAccountsService _accountsService;
        internal static object Id;

        public StudentService(AppDbContext context, IAccountsService accountsService)
        {
            _context = context;
            _accountsService = accountsService;
        }
        public async Task<List<StudentDto>> GetAllStudents()
        {
            var students = await _context.Students
                .Include(s => s.Room)
                .ThenInclude(r => r.Dormitories)
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    RoomNumber = s.Room.RoomNumber,
                    DormName = s.Room.Dormitories.DormName
                }).ToListAsync();
            return students;
        }

        public async Task<object> GetStudents(StudentQueryDto q)
        {
            IQueryable<Student> query = _context.Students;
            if (q.RoomId.HasValue)
            {
                query = query.Where(s => s.RoomId == q.RoomId.Value);
            }
            //TÌm kiếm theo tên
            if (!string.IsNullOrEmpty(q.Search))
            {
                query = query.Where(s => s.FullName.Contains(q.Search));
            }
            //Sort
            if (!string.IsNullOrEmpty(q.SortBy))
            {
                if (q.SortBy.ToLower() == "fullname")
                {
                    query = q.Order?.ToLower() == "desc" ?
                        query.OrderByDescending(s => s.FullName) :
                        query.OrderBy(s => s.FullName);
                }
                else
                {
                    //Sort theo Id mặc định
                    query = q.Order?.ToLower() == "desc" ?
                        query.OrderByDescending(s => s.StudentId) :
                        query.OrderBy(s => s.StudentId);
                }
            }
            int totalRecords = await query.CountAsync();
            //Pagination
            var students = await query
                .Skip((q.Page - 1) * q.PageSize)
                .Take(q.PageSize)
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,

                    Email = s.Email,

                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,

                    PhoneNumber = s.PhoneNumber,
                    Major = s.Major,
                    AcademicYear = s.AcademicYear,

                    RoomNumber = s.Room.RoomNumber,
                    DormName = s.Room.Dormitories.DormName
                }).ToListAsync().ConfigureAwait(false); //Chạy query       
            return new
            {
                totalRecords = totalRecords,
                Page = q.Page,
                PageSize = q.PageSize,
                TotalPages = (int)System.Math.Ceiling((double)totalRecords / q.PageSize),
                Data = students
            };
        }

        public async Task<StudentDto> DetailStudent(int id)
        {
            var student = await _context.Students
                .Where(s => s.StudentId == id)
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,
                    PhoneNumber = s.PhoneNumber,
                    Major = s.Major,
                    AcademicYear = s.AcademicYear,
                    RoomNumber = s.Room != null
    ? s.Room.RoomNumber
    : null,

                    DormName = s.Room != null
    ? s.Room.Dormitories.DormName
    : null
                })
                .FirstOrDefaultAsync();

            if (student == null)
                throw new Exception("Student not found");

            return student;
        }

        public async Task DeleteStudent(int id)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var accounts = await _context.Accounts
                    .Where(a => a.StudentId == id)
                    .ToListAsync();
                if (accounts.Any())
                {
                    _context.Accounts.RemoveRange(accounts);
                }
                var student = await _context.Students.FindAsync(id);
                if (student == null)
                    throw new Exception("Student không tồn tại");
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task AddStudent(CreateStudentDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();
            try
            {
                var student = new Student
                {
                    FullName = dto.FullName,
                    Email = dto.Email,
                };
                _context.Students.Add(student);
                await _context.SaveChangesAsync();

                await _accountsService.CreateAccounts(
                        dto.Username,
                        dto.Password,
                        student.StudentId
                    );
                await transaction.CommitAsync();
            }
            catch 
            { 
                await transaction.RollbackAsync();
                throw;
            }

        }

        public async Task UpdateStudent(int id, UpdateStudentDto dto)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null)
                throw new Exception("invalid");
            student.FullName = dto.FullName;
            student.Email = dto.Email;

            student.Gender = dto.Gender;
            student.DateOfBirth = (DateTime)dto.DateOfBirth;

            student.PhoneNumber = dto.PhoneNumber;
            student.Major = dto.Major;
            student.AcademicYear = dto.AcademicYear;
            await _context.SaveChangesAsync();
        }

        public async Task<StudentDto> GetMyProfile(int studentId)
        {
            var student = await _context.Students
                .Where(s => s.StudentId == studentId)
                .Select(s => new StudentDto
                {
                    StudentId = s.StudentId,
                    FullName = s.FullName,
                    Email = s.Email,
                    DateOfBirth = s.DateOfBirth,
                    Gender = s.Gender,
                    PhoneNumber = s.PhoneNumber,
                    Major = s.Major,
                    AcademicYear = s.AcademicYear,
                    RoomNumber = s.Room != null
    ? s.Room.RoomNumber
    : null,

                    DormName = s.Room != null
    ? s.Room.Dormitories.DormName
    : null
                })
                .FirstOrDefaultAsync();

            if (student == null)
                throw new Exception("Student not found");

            return student;
        }

        public async Task UpdateMyProfile(
    int studentId,
    UpdateProfileDto dto)
        {
            var student =
                await _context.Students.FindAsync(studentId);

            if (student == null)
                throw new Exception("Student not found");

            student.FullName =
                dto.FullName;

            student.Email =
                dto.Email;

            student.Gender =
                dto.Gender;

            student.DateOfBirth =
                (DateTime)dto.DateOfBirth;

            student.PhoneNumber =
                dto.PhoneNumber;

            student.Major =
                dto.Major;

            student.AcademicYear =
                dto.AcademicYear;

            await _context.SaveChangesAsync();
        }
    }
}
