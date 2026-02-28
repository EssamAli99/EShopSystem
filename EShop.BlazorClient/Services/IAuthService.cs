using EShop.Shared.Common;
using EShop.Shared.DTOs;

namespace EShop.BlazorClient.Services;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto registerModel);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto loginModel);
    Task LogoutAsync();
}
