using Microsoft.IdentityModel.Tokens;
using Product_Management.Dto.Auth;
using Product_Management.Model;
using Product_Management.Repository.Interface;
using Product_Management.service.Interface;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace Product_Management.service.Implementation
{
    public class AuthService : IAuthService
    {

        private readonly IUserRepository _userRepository;
        private readonly IConfiguration _configuration;


        public AuthService(IUserRepository userRepository, IConfiguration configuration)
        {
            _userRepository = userRepository;
            _configuration = configuration;
        }




        public async Task<string?> LoginAsync(LoginDto dto)
        {

            var user = await _userRepository.GetByEmailAsync(dto.Email);
            if (user == null)
                return null;

            var isValidPassword =
                BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash);

            if (!isValidPassword)
                return null;

            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(ClaimTypes.Email, user.Email)
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_configuration["Jwt:Key"])
            );

            var token = new JwtSecurityToken(
                issuer: _configuration["Jwt:Issuer"],
                audience: _configuration["Jwt:Audience"],
                claims: claims,
                expires: DateTime.UtcNow.AddHours(2),
                signingCredentials:
                    new SigningCredentials(key, SecurityAlgorithms.HmacSha256)
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }



















        //    public async Task RegisterAsync(RegisterDto dto)
        //    {
        //        var user = new User
        //        {
        //            Name = dto.Name,
        //            Email = dto.Email,
        //            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
        //        };

        //        await _userRepository.AddAsync(user);
        //        await _userRepository.SaveAsync();
        //    }
        //}
        public async Task RegisterAsync(RegisterDto dto)
        {
            var existingUser = await _userRepository.GetByEmailAsync(dto.Email);
            if (existingUser != null)
                throw new Exception("Email already exists");

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password)
            };

            await _userRepository.AddAsync(user);
            await _userRepository.SaveAsync();
        }
    }
}

    











