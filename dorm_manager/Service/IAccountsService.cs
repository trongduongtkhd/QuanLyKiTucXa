using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public interface IAccountsService
    {
        Task CreateAccounts(string username, string password, int studentid);
        Task DeleteAccounts(int studentId);
    }
}
