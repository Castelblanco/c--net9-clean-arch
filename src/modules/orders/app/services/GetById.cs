using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Orders.App.Services;

public class BuildGetById(IOrderRepository repository)
{
    public async Task<OrderDOM> Execute(string id)
    {
        return await repository.GetById(id);
    }
}