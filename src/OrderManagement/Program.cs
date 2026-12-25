using OrderManagement.Infrastructure;
using OrderManagement.Models;
using OrderManagement.Pricing;
using OrderManagement.Services;
using OrderManagement.Validation;

namespace OrderManagement;

internal class Program
{
    private const string OrderLogFilePath = "order-history.txt";

    private static void Main()
    {
        var processor = CreateOrderProcessor(Console.Out);

        var total = processor.ProcessOrder(CreateSampleOrder());

        Console.WriteLine("Returned Total: " + total);

        processor.ShowOrderHistory();

        Console.ReadLine();
    }

    private static OrderProcessor CreateOrderProcessor(TextWriter output)
    {
        return new OrderProcessor(
            new OrderValidator(),
            new DiscountCalculator(),
            new OrderConsolePrinter(output),
            new FileOrderLogStore(OrderLogFilePath),
            new SimulatedEmailSender(output));
    }

    private static OrderRequest CreateSampleOrder()
    {
        return new OrderRequest
        {
            Items = new List<OrderItem>
            {
                new() { ProductName = "Laptop", Price = 50000, Quantity = 1, AvailableStock = 5 },
                new() { ProductName = "Mouse", Price = 1000, Quantity = 2, AvailableStock = 10 }
            },
            CustomerName = "Rahul",
            Email = "rahul@example.com",
            Address = "Patna, Bihar",
            PaymentMethod = "UPI",
            DiscountCode = "SAVE10",
            SendConfirmationEmail = true,
            UpdateInventory = true
        };
    }
}
