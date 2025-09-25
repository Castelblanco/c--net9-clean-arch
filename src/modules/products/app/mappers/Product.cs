using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Products.Domain.Dto;
using ServerCleanArch.Src.Modules.Products.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Products.App.Mappers;

public class ProductMappers : IMappers<ProductDOM, ProductAPI>
{
    public ProductDOM ApiToDom(ProductAPI item)
    {
        return new ProductDOM
        {
            Id = item._id ?? "",
            Name = item.name,
            Count = item.count,
            Price = item.price
        };
    }

    public ProductAPI DomToApi(ProductDOM item)
    {
        return new ProductAPI
        {
            _id = item.Id,
            name = item.Name,
            count = item.Count,
            price = item.Price
        };
    }
}