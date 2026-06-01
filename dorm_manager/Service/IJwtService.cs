using dorm_manager.Entity;
using System;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IJwtService
    {
        Task<string> GenerateToken(Accounts accounts);
        Task<String> Login(string username, string password);

    }
}
