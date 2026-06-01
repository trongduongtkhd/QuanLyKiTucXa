using dorm_manager.Entity;
using dorm_manager.Helper;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class AccountsService : IAccountsService
    {
        private readonly AppDbContext _context;
        public AccountsService(AppDbContext context)
        {
            _context = context;
        } 

        public async Task CreateAccounts(string username, string password, int studentid)
        {
            if (_context.Accounts.Any(a => a.Username == username))
                throw new Exception("Username already exists");
            var account = new Accounts
            {
                Username = username,
                Password = PasswordHasher.Hash(password),
                Role = "Student",
                StudentId = studentid
            };
            _context.Accounts.Add(account);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAccounts(int studentId)
        {
            var account = await _context.Accounts.FindAsync(studentId);
                if(account == null)
                throw new Exception("account không tồn tại");
            _context.Accounts.Remove(account);
            await _context.SaveChangesAsync();
        }
    }
}
