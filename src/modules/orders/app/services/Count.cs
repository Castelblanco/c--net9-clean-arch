using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Orders.App.Services;

public class BuildCount(IOrderRepository repository)
{
    public async Task<long> Execute(OrderFDOM filters)
    {
        return await repository.Count(filters);
    }
}