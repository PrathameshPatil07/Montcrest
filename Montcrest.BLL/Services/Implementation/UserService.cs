using Montcrest.BLL.Services.Interface;
using Montcrest.DAL.Model;
using Montcrest.DAL.Repository.Implementation;
using Montcrest.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.BLL.Services.Implementation
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public async Task AddUserAsync(User user)
        {
            await _repo.AddUserAsync(user);
        }

        public async Task<IEnumerable<User>> GetAllUsersAsync()
        {
            return await _repo.GetAllUsersAsync();
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _repo.GetUserByUsernameAsync(username);
        }
    }
}
