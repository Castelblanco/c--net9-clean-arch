using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Orders.App.Services;

public class BuildGetAll(IOrderRepository repository)
{
    public async Task<List<OrderDOM>> Execute(OrderFDOM filters)
    {
        return await repository.GetAll(filters);
    }
}