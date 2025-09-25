using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Products.App.Services;

public class BuildGetById(IProductRepository repository)
{
    public async Task<ProductDOM> Execute(string id)
    {
        return await repository.GetById(id);
    }
}