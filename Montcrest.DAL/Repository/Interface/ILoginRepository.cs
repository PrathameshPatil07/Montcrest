using Montcrest.DAL.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Montcrest.DAL.Repository.Interface
{
    public interface ILoginRepository
    {
        Task<bool> ValidateLoginAsync(Login login);
    }
}
