using EShop.Shared.Common;
using EShop.Shared.DTOs;

namespace EShop.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto model);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto model);
}
