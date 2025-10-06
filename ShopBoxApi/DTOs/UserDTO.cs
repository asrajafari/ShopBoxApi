
namespace ShopBoxApi.DTOs;

public record UserRegisterDTO(string Username, string Password);
public record UserLoginDTO(string Username, string Password);
public record UserResponseDTO(int Id, string Username, string Token);
