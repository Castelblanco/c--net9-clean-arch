using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

public interface IOrderRepository : IReadOperations<OrderDOM, OrderFDOM>, IWriteOperations<OrderDOM>
{

}