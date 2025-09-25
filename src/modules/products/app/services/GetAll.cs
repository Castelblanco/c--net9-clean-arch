using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Products.App.Services;

public class BuildGetAll(IProductRepository repository)
{
    public async Task<List<ProductDOM>> Execute(ProductFDOM filters)
    {
        return await repository.GetAll(filters);
    }
}