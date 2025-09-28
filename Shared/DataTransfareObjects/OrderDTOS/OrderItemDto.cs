namespace Shared.DataTransfareObjects.OrderDTOS
{
    public class OrderItemDto
    {
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; }
        public decimal price { get; set; }
        public int Quantity { get; set; }
    }
}