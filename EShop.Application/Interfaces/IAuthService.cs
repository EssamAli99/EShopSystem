using EShop.Application.Common;
using EShop.Application.DTOs;

namespace EShop.Application.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResponseDto>> RegisterAsync(RegisterDto model);
    Task<Result<AuthResponseDto>> LoginAsync(LoginDto model);
}
