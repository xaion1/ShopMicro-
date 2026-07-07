    namespace ShopMicro.UI.Models
    {
        public class ProductModels
        {
       

        public class ProductViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public decimal Price { get; set; }
            public int Stock { get; set; }
            public string ImageUrl { get; set; } = string.Empty;
            public string CategoryName { get; set; } = string.Empty;
        }

        public class CategoryViewModel
        {
            public int Id { get; set; }
            public string Name { get; set; } = string.Empty;
        }
    }
    }
