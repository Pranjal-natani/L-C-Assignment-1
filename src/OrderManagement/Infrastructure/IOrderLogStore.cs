namespace OrderManagement.Infrastructure;

public interface IOrderLogStore
{
    void Append(string orderId, string customerName, string email, decimal totalAmount);
}
