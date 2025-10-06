using Microsoft.EntityFrameworkCore;
using ShopBoxApi.Data;
using ShopBoxApi.DTOs;
using ShopBoxApi.Entities;
using ShopBoxApi.Logging;


namespace ShopBoxApi.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly ILogService _log;

    public ProductService(AppDbContext db, ILogService log)
    {
        _db = db;
        _log = log;
    }

    public async Task<IEnumerable<ProductDTO>> GetAllAsync()
    {
        return await _db.Products
            .Select(p => new ProductDTO(p.Id, p.Name, p.Price, p.Stock))
            .ToListAsync();
    }

    public async Task<ProductDTO?> GetByIdAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        return p == null ? null : new ProductDTO(p.Id, p.Name, p.Price, p.Stock);
    }

    public async Task<ProductDTO> CreateAsync(ProductCreateDTO dto)
    {
        var p = new Product { Name = dto.Name, Price = dto.Price, Stock = dto.Stock };
        _db.Products.Add(p);
        await _db.SaveChangesAsync();
        _log.Log($"Product created: {p.Id} - {p.Name}");
        return new ProductDTO(p.Id, p.Name, p.Price, p.Stock);
    }

    public async Task<ProductDTO?> UpdateAsync(int id, ProductUpdateDTO dto)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return null;
        p.Name = dto.Name;
        p.Price = dto.Price;
        p.Stock = dto.Stock;
        await _db.SaveChangesAsync();
        _log.Log($"Product updated: {p.Id}");
        return new ProductDTO(p.Id, p.Name, p.Price, p.Stock);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _db.Products.FindAsync(id);
        if (p == null) return false;
        _db.Products.Remove(p);
        await _db.SaveChangesAsync();
        _log.Log($"Product deleted: {id}");
        return true;
    }
}