using Microsoft.EntityFrameworkCore;
using ShopMicro.Product.API.Data;
using ShopMicro.Product.API.DTOs;
using static ShopMicro.Product.API.DTOs.ProductDTOs;

namespace ShopMicro.Product.API.Services;

public class ProductService
{
    private readonly ProductDbContext _db;

    public ProductService(ProductDbContext db)
    {
        _db = db;
    }

    public async Task<List<ProductResponse>> GetAllAsync(int? categoryId = null)
    {
        var query = _db.Products.Include(p => p.Category).AsQueryable();

        if (categoryId.HasValue)
            query = query.Where(p => p.CategoryId == categoryId);

        return await query.Select(p => new ProductResponse(
            p.Id, p.Name, p.Description, p.Price,
            p.Stock, p.ImageUrl, p.Category.Name
        )).ToListAsync();
    }

    public async Task<ProductResponse?> GetByIdAsync(int id)
    {
        return await _db.Products
            .Include(p => p.Category)
            .Where(p => p.Id == id)
            .Select(p => new ProductResponse(
                p.Id, p.Name, p.Description, p.Price,
                p.Stock, p.ImageUrl, p.Category.Name
            ))
            .FirstOrDefaultAsync();
    }

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request)
    {
        var product = new Entities.Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Stock = request.Stock,
            ImageUrl = request.ImageUrl,
            CategoryId = request.CategoryId
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        await _db.Entry(product).Reference(p => p.Category).LoadAsync();

        return new ProductResponse(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.ImageUrl,
            product.Category.Name
        );
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductRequest request)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return false;

        product.Name = request.Name;
        product.Description = request.Description;
        product.Price = request.Price;
        product.Stock = request.Stock;
        product.ImageUrl = request.ImageUrl;

        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product == null) return false;

        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<List<CategoryResponse>> GetCategoriesAsync()
    {
        return await _db.Categories
            .Select(c => new CategoryResponse(c.Id, c.Name))
            .ToListAsync();
    }
}