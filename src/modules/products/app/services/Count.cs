using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Products.App.Services;

public class BuildCount(IProductRepository repository)
{
    public async Task<long> Execute(ProductFDOM filters)
    {
        return await repository.Count(filters);
    }
}