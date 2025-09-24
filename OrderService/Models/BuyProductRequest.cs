namespace OrderService.Models
{
    public class BuyProductRequest
    {
        public int ProductId { get; set; }
        public int CustomerId { get; set; }
        public int Quantity { get; set; }
    }
}