using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class ProductService : IProductService
{
    private readonly IUnitOfWork _unitOfWork;

    public ProductService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<ProductResponseDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var products = await _unitOfWork.Products.GetAllAsync(cancellationToken);
        return products.Select(MapToResponseDto);
    }

    public async Task<ProductResponseDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        return product == null ? null : MapToResponseDto(product);
    }

    public async Task<ProductResponseDto> CreateAsync(CreateProductDto createDto, string currentUser, CancellationToken cancellationToken = default)
    {
        var product = new Product
        {
            ProductName = createDto.ProductName,
            CreatedBy = currentUser,
            CreatedOn = DateTime.UtcNow,
            Items = createDto.Items.Select(i => new Item { Quantity = i.Quantity }).ToList()
        };

        await _unitOfWork.Products.AddAsync(product, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return MapToResponseDto(product);
    }

    public async Task<bool> UpdateAsync(int id, UpdateProductDto updateDto, string currentUser, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null) return false;

        product.ProductName = updateDto.ProductName;
        product.ModifiedBy = currentUser;
        product.ModifiedOn = DateTime.UtcNow;

        _unitOfWork.Products.Update(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var product = await _unitOfWork.Products.GetByIdAsync(id, cancellationToken);
        if (product == null) return false;

        _unitOfWork.Products.Delete(product);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return true;
    }

    private static ProductResponseDto MapToResponseDto(Product p) =>
        new(
            p.Id,
            p.ProductName,
            p.CreatedBy,
            p.CreatedOn,
            p.ModifiedBy,
            p.ModifiedOn,
            p.Items.Select(i => new ItemDto(i.Id, i.ProductId, i.Quantity)).ToList()
        );
}
