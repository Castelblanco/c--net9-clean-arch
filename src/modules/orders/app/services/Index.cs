using ServerCleanArch.Src.Modules.Orders.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

namespace ServerCleanArch.Src.Modules.Orders.App.Services;

public class OrderServices(IOrderRepository repository, IProductRepository productRepository)
{
    public Func<OrderFDOM, Task<long>> Count = new BuildCount(repository).Execute;
    public Func<OrderFDOM, Task<List<OrderDOM>>> GetAll = new BuildGetAll(repository).Execute;
    public Func<string, Task<OrderDOM>> GetById = new BuildGetById(repository).Execute;
    public Func<OrderDOM, Task<OrderDOM>> Create = new BuildCreate(repository, productRepository).Execute;
}