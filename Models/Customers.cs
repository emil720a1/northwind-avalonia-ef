namespace NorthwindEfDesktop.Models;

public class Customers
{
    public string CustomerId { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public string? Country { get; set; }
}