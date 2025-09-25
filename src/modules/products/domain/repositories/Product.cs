using ServerCleanArch.Src.Modules.Common.Interfaces;
using ServerCleanArch.Src.Modules.Products.Domain.Entities;

namespace ServerCleanArch.Src.Modules.Products.Domain.Repository;

public interface IProductRepository : IReadOperations<ProductDOM, ProductFDOM>, IWriteOperations<ProductDOM>
{

}