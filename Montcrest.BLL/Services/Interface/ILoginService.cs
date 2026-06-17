using Montcrest.DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.BLL.Services.Interface
{
    public interface ILoginService
    {
        Task<bool> ValidateLoginAsync(Login login);
    }
}
