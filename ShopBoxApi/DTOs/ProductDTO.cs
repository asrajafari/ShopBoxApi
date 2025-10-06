namespace ShopBoxApi.DTOs;

public record ProductDTO(int Id, string Name, decimal Price, int Stock);

public record ProductCreateDTO(string Name, decimal Price, int Stock);
public record ProductUpdateDTO(string Name, decimal Price, int Stock);