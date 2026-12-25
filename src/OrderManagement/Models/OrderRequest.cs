namespace OrderManagement.Models;

public class OrderRequest
{
    public List<OrderItem>? Items { get; init; }
    public string? CustomerName { get; init; }
    public string? Email { get; init; }
    public string? Address { get; init; }
    public string? PaymentMethod { get; init; }
    public string? DiscountCode { get; init; }
    public bool SendConfirmationEmail { get; init; }
    public bool UpdateInventory { get; init; }
}
