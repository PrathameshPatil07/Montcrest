using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Montcrest.DAL.Data;
using Montcrest.DAL.Model;
using Montcrest.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.DAL.Repository.Implementation
{
    public class LoginRepository : ILoginRepository
    {
        private readonly AppDbContext _context;

        public LoginRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> ValidateLoginAsync(Login login)
        {
            var user = await _context.Users
        .FirstOrDefaultAsync(u => u.username == login.username);

            if (user == null)
                return false;

            var passwordHasher = new PasswordHasher<User>();

            var result = passwordHasher.VerifyHashedPassword(
                user,
                user.password,
                login.password);

            return result == PasswordVerificationResult.Success;
        }
    }
}
