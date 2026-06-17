using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Montcrest.BLL.Services.Interface;
using Montcrest.DAL.Model;

namespace Montcrest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public async Task<IActionResult> Login(Login login)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool isValid = await _loginService.ValidateLoginAsync(login);

            if (isValid)
            {
                return Ok(new
                {
                    Message = "Login Successful"
                });
            }

            return Unauthorized(new
            {
                Message = "Invalid Username or Password"
            });
        }
    }
}
