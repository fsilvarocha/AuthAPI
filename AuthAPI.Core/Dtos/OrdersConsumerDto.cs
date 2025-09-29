namespace AuthAPI.Core.Dtos;

public class OrdersConsumerDto
{
    public int OrderId { get; set; }
    public string? Customer { get; set; }
    public double Total { get; set; }
}
