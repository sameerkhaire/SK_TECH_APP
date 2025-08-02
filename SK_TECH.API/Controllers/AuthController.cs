using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SK_TECH.DomainModels.Entites;
using SK_TECH.Services.Interface;
using SK_TECH.Shared_Utilies.Model;

namespace SK_TECH.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        IAuthService _authService;
            public AuthController(IAuthService authService)
            {
                _authService = authService;
            }

            [HttpPost]
            public IActionResult CreateUser(UserSignUpModel model)
            {
                User user = new User
                {
                    Name = model.Name,
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };
                bool result = _authService.CreateUser(user, model.Password);
                if (result)
                {
                    return StatusCode(StatusCodes.Status201Created);
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
            }

            [HttpPost]
            public UserModel ValidateUser(LoginModel model)
            {
                return _authService.AuthenticateUser(model.Username, model.Password);
            }

            [HttpPost]

            public IActionResult CreateAdminUser(UserSignUpModel model)
            {
                User user = new User
                {
                    Name = model.Name,
                    UserName = model.Email,
                    Email = model.Email,
                    PhoneNumber = model.PhoneNumber
                };
                bool result = _authService.CreateAdminUser(user, model.Password);
                if (result)
                {
                    return StatusCode(StatusCodes.Status201Created);
                }
                else
                {
                    return StatusCode(StatusCodes.Status400BadRequest);
                }
            }
    }
}
