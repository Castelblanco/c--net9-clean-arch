namespace ServerCleanArch.Src.Modules.Products.Domain.Dto;

public interface IProductAPI
{
    string? _id { get; set; }
    string name { get; set; }
    float price { get; set; }
    int count { get; set; }
}

public class ProductAPI : IProductAPI
{
    public string? _id { get; set; } = null!;
    public string name { get; set; } = null!;
    public float price { get; set; }
    public int count { get; set; }
}

public class ProductFAPI
{
    string? name { get; set; }
    int? price { get; set; }
}