using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Products.App.Services;

public class BuildCreate(IProductRepository repository)
{
    public async Task<ProductDOM> Execute(ProductDOM product)
    {
        return await repository.Create(product);
    }
}