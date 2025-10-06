using ShopBoxApi.DTOs;

namespace ShopBoxApi.Services;

public interface IUserService
{
    Task<UserResponseDTO> RegisterAsync(UserRegisterDTO dto);
    Task<string?> AuthenticateAsync(UserLoginDTO dto);
    Task<UserResponseDTO?> GetByIdAsync(int id);
}