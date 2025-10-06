using ShopBoxApi.DTOs;


namespace ShopBoxApi.Services;

public interface IOrderService
{
    Task<OrderResponseDTO> CreateOrderAsync(int userId, OrderCreateDTO dto);
    Task<IEnumerable<OrderResponseDTO>> GetOrdersByUserAsync(int userId);
}