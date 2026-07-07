namespace ShopMicro.UI.Models
{
    public class CartModels
    {
        public class AddToCartViewModel
        {
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal ProductPrice { get; set; }
            public string ProductImageUrl { get; set; } = string.Empty;
            public int Quantity { get; set; } = 1;
        }

        public class CartItemViewModel
        {
            public int Id { get; set; }
            public int ProductId { get; set; }
            public string ProductName { get; set; } = string.Empty;
            public decimal ProductPrice { get; set; }
            public string ProductImageUrl { get; set; } = string.Empty;
            public int Quantity { get; set; }
            public decimal TotalPrice { get; set; }
        }

        public class CartSummaryViewModel
        {
            public List<CartItemViewModel> Items { get; set; } = new();
            public int TotalItems { get; set; }
            public decimal TotalAmount { get; set; }
        }
    }
}
