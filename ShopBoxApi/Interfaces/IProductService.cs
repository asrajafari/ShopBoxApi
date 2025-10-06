using ShopBoxApi.DTOs;

namespace ShopBoxApi.Services;

public interface IProductService
{
    Task<IEnumerable<ProductDTO>> GetAllAsync();
    Task<ProductDTO?> GetByIdAsync(int id);
    Task<ProductDTO> CreateAsync(ProductCreateDTO dto);
    Task<ProductDTO?> UpdateAsync(int id, ProductUpdateDTO dto);
    Task<bool> DeleteAsync(int id);
}