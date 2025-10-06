namespace ShopBoxApi.DTOs;

public record OrderItemDTO(int ProductId, int Quantity);
public record OrderCreateDTO(List<OrderItemDTO> Items);
public record OrderResponseDTO(int Id, int UserId, DateTime CreatedAt, List<OrderItemDTO> Items);