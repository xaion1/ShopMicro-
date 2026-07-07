namespace ShopMicro.Order.API.Events
{
    public class OrderCreatedEvent
    {

        public int OrderId { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime OrderDate { get; set; }
        public List<OrderCreatedEventItem> Items { get; set; } = new();
    }

    public class OrderCreatedEventItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
