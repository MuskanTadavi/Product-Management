//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Product_Management.Dto.Auth;
//using Product_Management.service.Interface;


//namespace Product_Management.Controllers
//{
//    [Route("api/[controller]")]
//    [ApiController]
//    public class AuthController : ControllerBase
//    {
//        private readonly IAuthService _authService;

//        public AuthController(IAuthService authService)
//        {
//            _authService = authService;
//        }

//        // POST: api/auth/register

//        [HttpPost("register")]
//        public async Task<IActionResult> Register(RegisterDto dto)
//        {
//            await _authService.RegisterAsync(dto);
//            return Ok(new { message = "User registered successfully" });
//        }

//        // POST: api/auth/login

//        [HttpPost("login")]
//        public async Task<IActionResult> Login(LoginDto dto)
//        {
//            var token = await _authService.LoginAsync(dto);

//            if (token == null)
//                return Unauthorized(new { message = "Invalid email or password" });

//            return Ok(new { token });
//        }
//    }
//}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Product_Management.Dto.Auth;
using Product_Management.service.Interface;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    // POST: api/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        try
        {
            await _authService.RegisterAsync(dto);
            return StatusCode(StatusCodes.Status201Created,
                new { message = "User registered successfully" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    // POST: api/auth/login
    //[AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var token = await _authService.LoginAsync(dto);

        if (string.IsNullOrEmpty(token))
            return Unauthorized(new { message = "Invalid email or password" });

        return Ok(new { token });
    }


}
