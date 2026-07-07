namespace ShopMicro.Cart.API.DTOs;

public record AddToCartRequest(
    int ProductId,
    string ProductName,
    decimal ProductPrice,
    string ProductImageUrl,
    int Quantity
);

public record UpdateCartItemRequest(int Quantity);

public record CartItemResponse(
    int Id,
    int ProductId,
    string ProductName,
    decimal ProductPrice,
    string ProductImageUrl,
    int Quantity,
    decimal TotalPrice
);

public record CartSummaryResponse(
    List<CartItemResponse> Items,
    int TotalItems,
    decimal TotalAmount
);