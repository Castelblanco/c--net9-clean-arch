using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Products.Domain.Entities;

public class ProductWrappers : IWrappers<ProductDOM, ProductDAL>
{
    public ProductDOM DalToDom(ProductDAL item)
    {
        return new ProductDOM
        {
            Id = item._id,
            Name = item.name,
            Price = item.price,
            Count = item.count,
        };
    }

    public ProductDAL DomToDal(ProductDOM item)
    {
        return new ProductDAL
        {
            _id = item.Id,
            name = item.Name,
            price = item.Price,
            count = item.Count,
        };
    }
}