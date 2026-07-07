namespace ShopMicro.Product.API.DTOs
{
    public class ProductDTOs
    {

        public record ProductResponse(
    int Id,
    string Name,
    string Description,
    decimal Price,
    int Stock,
    string ImageUrl,
    string CategoryName
);

        public record CreateProductRequest(
            string Name,
            string Description,
            decimal Price,
            int Stock,
            string ImageUrl,
            int CategoryId
        );

        public record UpdateProductRequest(
            string Name,
            string Description,
            decimal Price,
            int Stock,
            string ImageUrl
        );

        public record CategoryResponse(int Id, string Name);
    }


}
