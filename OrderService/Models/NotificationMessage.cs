namespace OrderService.Models
{

    public class NotificationMessage
    {
        public int CustomerId { get; set; }
        public string Message { get; set; } = string.Empty;
    }
}