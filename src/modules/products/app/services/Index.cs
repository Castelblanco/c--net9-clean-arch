using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Products.App.Services;

public class ProductServices(IProductRepository repository)
{
    public Func<string, Task<ProductDOM>> GetById = new BuildGetById(repository).Execute;
    public Func<ProductFDOM, Task<List<ProductDOM>>> GetAll = new BuildGetAll(repository).Execute;
    public Func<ProductFDOM, Task<long>> Count = new BuildCount(repository).Execute;
    public Func<ProductDOM, Task<ProductDOM>> Create = new BuildCreate(repository).Execute;
    public Func<ProductDOM, Task<ProductDOM>> Update = new BuildUpdate(repository).Execute;
}

