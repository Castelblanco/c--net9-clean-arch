using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Orders.Domain.Dto;
using ServerCleanArch.Src.Modules.Orders.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.App.Mappers;

public class OrderMappers : IMappers<OrderDOM, OrderAPI>
{

    private readonly ProductMappers _productMappers = new ProductMappers();

    public OrderDOM ApiToDom(OrderAPI item)
    {
        return new OrderDOM
        {
            Id = item._id ?? "",
            Name = item.name,
            Products = item.products.Select(_productMappers.ApiToDom).ToList(),
            CreatedAt = DateTimeOffset.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        };
    }

    public OrderAPI DomToApi(OrderDOM item)
    {
        return new OrderAPI
        {
            _id = item.Id,
            name = item.Name,
            products = item.Products.Select(_productMappers.DomToApi).ToList(),
            total_price = item.TotalPrice,
            created_at = item.CreatedAt,
            updated_at = item.UpdatedAt
        };
    }
}