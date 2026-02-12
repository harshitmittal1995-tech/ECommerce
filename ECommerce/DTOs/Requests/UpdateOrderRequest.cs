namespace ECommerce.DTOs.Requests;

public class UpdateOrderRequest
{
    public string? CustomerName { get; set; }
    public string? Status { get; set; }
    public byte[]? RowVersion { get; set; }
}
