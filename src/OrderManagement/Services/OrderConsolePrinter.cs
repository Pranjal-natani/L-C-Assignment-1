using OrderManagement.Models;

namespace OrderManagement.Services;

public class OrderConsolePrinter
{
    private const string DoubleLine = "================================";
    private const string SingleLine = "--------------------------------";

    private readonly TextWriter _output;

    public OrderConsolePrinter(TextWriter output)
    {
        _output = output;
    }

    public void PrintHeader()
    {
        _output.WriteLine(DoubleLine);
        _output.WriteLine("       ORDER PROCESSING");
        _output.WriteLine(DoubleLine);
    }

    public void PrintMessage(string message) => _output.WriteLine(message);

    public void PrintPaymentSelected(string paymentMethod)
    {
        _output.WriteLine($"{paymentMethod} payment selected.");
    }

    public void PrintCustomerDetails(OrderRequest request)
    {
        _output.WriteLine(SingleLine);
        _output.WriteLine($"Customer: {request.CustomerName}");
        _output.WriteLine($"Email: {request.Email}");
        _output.WriteLine($"Address: {request.Address}");
        _output.WriteLine($"Payment: {request.PaymentMethod}");
        _output.WriteLine(SingleLine);
    }

    public void PrintItem(OrderItem item)
    {
        _output.WriteLine($"{item.ProductName} | {item.Quantity} | {item.Price} | {item.LineTotal}");
    }

    public void PrintSummary(decimal subtotal, decimal discount, decimal finalAmount, string orderId)
    {
        _output.WriteLine(SingleLine);
        _output.WriteLine($"Subtotal: {subtotal}");
        _output.WriteLine($"Discount: {discount}");
        _output.WriteLine($"Final Amount: {finalAmount}");
        _output.WriteLine($"Order ID: {orderId}");
    }

    public void PrintSuccess()
    {
        _output.WriteLine("Order processed successfully.");
        _output.WriteLine(DoubleLine);
    }

    public void PrintOrderHistory(IEnumerable<string> orderHistory)
    {
        _output.WriteLine("ORDER HISTORY");

        foreach (var entry in orderHistory)
            _output.WriteLine(entry);
    }
}
