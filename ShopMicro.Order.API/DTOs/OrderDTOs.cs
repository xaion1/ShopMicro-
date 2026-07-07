namespace ShopMicro.Order.API.DTOs;

public record CreateOrderRequest(
    string ShippingAddress,
    List<OrderItemRequest> Items
);

public record OrderItemRequest(
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity
);

public record OrderResponse(
    int Id,
    string Status,
    decimal TotalAmount,
    string ShippingAddress,
    DateTime OrderDate,
    List<OrderItemResponse> Items
);

public record OrderItemResponse(
    int ProductId,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    decimal TotalPrice
);