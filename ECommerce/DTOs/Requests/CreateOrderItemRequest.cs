namespace ECommerce.DTOs.Requests;

public class CreateOrderItemRequest
{
    public string ProductName { get; set; } = null!;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
}
