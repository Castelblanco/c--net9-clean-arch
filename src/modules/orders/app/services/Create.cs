using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Orders.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Orders.App.Services;

public class BuildCreate(IOrderRepository repository, IProductRepository productRepository)
{
    public async Task<OrderDOM> Execute(OrderDOM order)
    {
        var idsProduct = order.Products.Select(p => p.Id).ToList();
        var productsFind = await productRepository.GetAll(new ProductFDOM
        {
            Ids = idsProduct,
        });

        var productsInOrder = new List<ProductDOM>();
        foreach (var product in productsFind)
        {
            var productFind = order.Products.Find(p => p.Id == product.Id);
            if (productFind == null) continue;
            if (product.Count < productFind.Count)
            {
                throw new ErrorBadRequest($"There aren't enough product, id {productFind.Id}");
            }

            product.SubtractCount(productFind.Count);
            productsInOrder.Add(new ProductDOM
            {
                Id = product.Id,
                Name = product.Name,
                Price = product.Price,
                Count = productFind.Count,
            });
        }

        order.Products = productsInOrder;
        order.TotalPrice = productsInOrder.Aggregate(0f, (acc, p) => acc + (p.Price * p.Count));
        var newOrder = await repository.Create(order);
        await productRepository.UpdateMany(productsFind);
        return newOrder;
    }
}