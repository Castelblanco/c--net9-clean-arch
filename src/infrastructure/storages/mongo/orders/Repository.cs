using MongoDB.Bson;
using MongoDB.Driver;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Orders.Domain.Entities;

public class OrderMongoRepository : IOrderRepository
{
    private readonly OrdersWrappers _wrappers = new OrdersWrappers();
    private readonly IMongoCollection<OrderDAL> _collection;

    public OrderMongoRepository()
    {
        _collection = MongoClient.DB.GetCollection<OrderDAL>("orders");
    }

    public async Task<long> Count(OrderFDOM filters)
    {
        return await _collection.CountDocumentsAsync(FilterDomToDal(filters));
    }

    public async Task<List<OrderDOM>> GetAll(OrderFDOM filters)
    {
        var orders = await _collection.Find(FilterDomToDal(filters)).ToListAsync();
        return orders.Select(_wrappers.DalToDom).ToList();
    }

    public async Task<OrderDOM> GetById(string id)
    {
        try
        {
            var order = await _collection.Find(o => o._id == id).FirstOrDefaultAsync();
            if (order == null) throw new ErrorResourceNotFound($"Order with id {id}, not exist");
            return _wrappers.DalToDom(order);
        }
        catch (FormatException)
        {
            throw new ErrorStorages(new Exception($"Order with id {id}, not exist"));
        }
        catch (Exception err)
        {
            throw new ErrorStorages(err);
        }
    }

    public async Task<OrderDOM> Create(OrderDOM item)
    {
        var dal = _wrappers.DomToDal(item);
        await _collection.InsertOneAsync(dal);
        item.Id = dal._id;
        return item;
    }

    public async Task<OrderDOM> Update(OrderDOM item)
    {
        await _collection.ReplaceOneAsync(o => o._id == item.Id, _wrappers.DomToDal(item));
        return item;
    }

    public Task<List<OrderDOM>> UpdateMany(List<OrderDOM> items)
    {
        throw new NotImplementedException();
    }

    public async Task Delete(string id)
    {
        await _collection.DeleteOneAsync(o => o._id == id);
    }

    private FilterDefinition<OrderDAL> FilterDomToDal(OrderFDOM filters)
    {
        var builder = Builders<OrderDAL>.Filter;
        var filter = builder.Empty;

        if (filters.Name != null)
        {
            filter &= builder.Regex(o => o.name, new BsonRegularExpression(filters.Name, "i"));
        }

        if (filters.TotalPrice != null)
        {
            filter &= builder.Lte(o => o.total_price, filters.TotalPrice);
        }

        return filter;
    }
}