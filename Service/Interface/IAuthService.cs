using Product_Management.Dto.Auth;


namespace Product_Management.service.Interface
{
    public interface IAuthService
    {
        Task RegisterAsync(RegisterDto dto);
        Task<string?> LoginAsync(LoginDto dto);
    }
}
