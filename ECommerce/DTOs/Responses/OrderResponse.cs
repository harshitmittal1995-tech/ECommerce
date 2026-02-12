namespace ECommerce.DTOs.Responses;

public class OrderResponse
{
    public int Id { get; set; }
    public string CustomerName { get; set; } = null!;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = null!;
    public decimal TotalAmount { get; set; }
    public List<OrderItemResponse> OrderItems { get; set; } = new();
    public byte[]? RowVersion { get; set; }
}
