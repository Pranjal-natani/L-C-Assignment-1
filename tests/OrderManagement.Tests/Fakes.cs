using OrderManagement.Infrastructure;

namespace OrderManagement.Tests;

public class FakeOrderLogStore : IOrderLogStore
{
    public List<(string OrderId, string CustomerName, string Email, decimal TotalAmount)> Entries { get; } = new();

    public void Append(string orderId, string customerName, string email, decimal totalAmount)
    {
        Entries.Add((orderId, customerName, email, totalAmount));
    }
}

public class FakeEmailSender : IConfirmationEmailSender
{
    public List<string> Recipients { get; } = new();

    public void Send(string email) => Recipients.Add(email);
}
