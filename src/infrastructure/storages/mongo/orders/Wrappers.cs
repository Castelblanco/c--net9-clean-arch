using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

public class OrdersWrappers : IWrappers<OrderDOM, OrderDAL>
{
    private readonly ProductWrappers _productWrappers = new ProductWrappers();
    public OrderDOM DalToDom(OrderDAL item)
    {
        return new OrderDOM
        {
            Id = item._id,
            Name = item.name,
            Products = item.products.Select(_productWrappers.DalToDom).ToList(),
            TotalPrice = item.total_price,
            CreatedAt = item.created_at,
            UpdatedAt = item.updated_at
        };
    }

    public OrderDAL DomToDal(OrderDOM item)
    {
        return new OrderDAL
        {
            _id = item.Id,
            name = item.Name,
            products = item.Products.Select(_productWrappers.DomToDal).ToList(),
            total_price = item.TotalPrice,
            created_at = item.CreatedAt,
            updated_at = item.UpdatedAt
        };
    }
}