using Montcrest.BLL.Services.Interface;
using Montcrest.DAL.Model;
using Montcrest.DAL.Repository.Interface;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.BLL.Services.Implementation
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;

        public LoginService(ILoginRepository loginRepository)
        {
            _loginRepository = loginRepository;
        }

        public async Task<bool> ValidateLoginAsync(Login login)
        {
            return await _loginRepository.ValidateLoginAsync(login);
        }
    }
}
