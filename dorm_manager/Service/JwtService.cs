using dorm_manager.Entity;
using dorm_manager.Helper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace dorm_manager.Service
{
    public class JwtService : IJwtService
    {
        private readonly AppDbContext _context;
        private readonly IConfiguration _configuration;
        public JwtService(AppDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }
        public async Task<string> GenerateToken(Accounts accounts)
        {
            //lưu thông tin user vào claims
            var claims = new[]
            {
                new Claim("accountsName", accounts.Username), //lưu username vào claim
                new Claim("accountsId", accounts.Id.ToString()), //lưu id vào claim

                new Claim("studentId", accounts.StudentId.ToString()),
                new Claim(ClaimTypes.Role, accounts.Role) //lưu role vào claim
            };
            //key bảo mật
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:Key"]));
            //ký token
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
            //tạo token
            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: System.DateTime.Now.AddMinutes(int.Parse(_configuration["Jwt:ExpireMinutes"])), //thời gian hết hạn
                signingCredentials: creds
            );
            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);
            return await Task.FromResult(tokenString);
        }

        public async Task<string> Login(string username, string password)
        {
            var hash = PasswordHasher.Hash(password);
            var user = _context.Accounts.FirstOrDefault(a => a.Username == username && a.Password == hash);
            if(user == null)
            {
                return null;
            }
            var Token = await GenerateToken(user);
            return Token;   
        }


    }
}
