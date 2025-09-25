using ServerCleanArch.Src.Modules.Products.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Orders.Domain.Entities;

public class OrderDOM
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public List<ProductDOM> Products { get; set; } = new List<ProductDOM>();
    public float TotalPrice { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
    public DateTimeOffset UpdatedAt { get; set; }
}

public class OrderFDOM
{
    public string? Name { get; set; }
    public float? TotalPrice { get; set; }
}