using MongoDB.Driver;
using ServerCleanArch.Src.Modules.Auth.Domain.Entities;
using ServerCleanArch.Src.Modules.Auth.Domain.Repository;

public class AuthKeysMongoRepository : IAuthKeysRepository
{

    private readonly AuthKeysWrappers _wrappers = new AuthKeysWrappers();
    private IMongoCollection<AuthKeysDAL> _collection;

    public AuthKeysMongoRepository()
    {
        _collection = MongoClient.DB.GetCollection<AuthKeysDAL>("auth_keys");
    }

    public Task<long> Count(AuthKeysFDOM filters)
    {
        throw new NotImplementedException();
    }

    public async Task<List<AuthKeysDOM>> GetAll(AuthKeysFDOM filters)
    {
        var keys = await _collection.Find(FilterDomToDal(filters)).ToListAsync();
        return keys.Select(_wrappers.DalToDom).ToList();
    }

    public Task<AuthKeysDOM> GetById(string id)
    {
        throw new NotImplementedException();
    }

    public async Task<AuthKeysDOM> Create(AuthKeysDOM item)
    {
        var dal = _wrappers.DomToDal(item);
        await _collection.InsertOneAsync(dal);
        item.Id = dal._id;
        return item;
    }

    public Task<AuthKeysDOM> Update(AuthKeysDOM item)
    {
        throw new NotImplementedException();
    }

    public Task<List<AuthKeysDOM>> UpdateMany(List<AuthKeysDOM> items)
    {
        throw new NotImplementedException();
    }

    public Task Delete(string id)
    {
        throw new NotImplementedException();
    }

    private FilterDefinition<AuthKeysDAL> FilterDomToDal(AuthKeysFDOM filters)
    {
        var builder = Builders<AuthKeysDAL>.Filter;
        var filter = builder.Empty;

        if (filters.ResourceId != null)
        {
            filter &= builder.Eq(a => a.resource_id, filters.ResourceId);
        }

        return filter;
    }
}