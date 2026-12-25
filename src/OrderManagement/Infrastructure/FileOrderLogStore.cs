namespace OrderManagement.Infrastructure;

public class FileOrderLogStore : IOrderLogStore
{
    private readonly string _filePath;

    public FileOrderLogStore(string filePath)
    {
        _filePath = filePath;
    }

    public void Append(string orderId, string customerName, string email, decimal totalAmount)
    {
        var line = $"{orderId},{customerName},{email},{totalAmount}{Environment.NewLine}";
        File.AppendAllText(_filePath, line);
    }
}
