namespace Application.DTOs;

public record ItemDto(int Id, int ProductId, int Quantity);
public record CreateItemDto(int Quantity);

public record ProductResponseDto(
    int Id,
    string ProductName,
    string CreatedBy,
    DateTime CreatedOn,
    string? ModifiedBy,
    DateTime? ModifiedOn,
    List<ItemDto> Items
);

public record CreateProductDto(
    string ProductName,
    List<CreateItemDto> Items
);

public record UpdateProductDto(
    string ProductName,
    List<CreateItemDto> Items
);
