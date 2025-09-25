using ServerCleanArch.Src.Modules.Products.Domain.Dto;

namespace ServerCleanArch.Src.Modules.Orders.Domain.Dto;

public class OrderAPI
{
    public string? _id { get; set; } = null!;
    public required string name { get; set; }
    public required List<ProductAPI> products { get; set; }
    public float total_price { get; set; }
    public DateTimeOffset created_at { get; set; }
    public DateTimeOffset updated_at { get; set; }
}

public class OrderFAPI
{
    public string? name { get; set; }
    public float? total_price { get; set; }
}