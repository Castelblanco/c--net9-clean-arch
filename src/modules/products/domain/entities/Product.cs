namespace ServerCleanArch.Src.Modules.Products.Domain.Entities;

public class ProductDOM
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public float Price { get; set; }
    public int Count { get; set; }

    public void SubtractCount()
    {
        Count--;
    }

    public void SubtractCount(int subtCount)
    {
        Count = Count - subtCount;
    }
}

public class ProductFDOM
{
    public List<string>? Ids { get; set; }
    public string? Name { get; set; }
    public float? Price { get; set; }
}