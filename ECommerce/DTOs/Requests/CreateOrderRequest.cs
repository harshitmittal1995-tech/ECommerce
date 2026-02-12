namespace ECommerce.DTOs.Requests;

public class CreateOrderRequest
{
    public string CustomerName { get; set; } = null!;
    public string Status { get; set; } = null!;
    public List<CreateOrderItemRequest> OrderItems { get; set; } = new();
}
