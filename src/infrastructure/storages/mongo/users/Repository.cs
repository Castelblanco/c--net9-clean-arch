using MongoDB.Driver;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Users.Domain.Entities;
using ServerCleanArch.Src.Modules.Users.Domain.Repository;

public class UserMongoRepository : IUserRepository
{
    private readonly UserWrappers _wrappers = new UserWrappers();
    private readonly IMongoCollection<UserDAL> _collection;

    public UserMongoRepository()
    {
        _collection = MongoClient.DB.GetCollection<UserDAL>("users");
    }

    public async Task<long> Count(UserFDOM filters)
    {
        return await _collection.CountDocumentsAsync(FilterDomToDal(filters));
    }

    public async Task<List<UserDOM>> GetAll(UserFDOM filters)
    {
        var users = await _collection.Find(FilterDomToDal(filters)).ToListAsync();
        return users.Select(_wrappers.DalToDom).ToList();
    }

    public async Task<UserDOM> GetById(string id)
    {
        try
        {
            var user = await _collection.Find(u => u._id == id).FirstOrDefaultAsync();
            if (user == null) throw new ErrorResourceNotFound($"User with id {id}, not exist");
            return _wrappers.DalToDom(user);
        }
        catch (FormatException)
        {
            throw new ErrorStorages(new Exception($"User with id {id}, not exist"));
        }
        catch (Exception err)
        {
            throw new ErrorStorages(err);
        }
    }

    public async Task<UserDOM> Create(UserDOM item)
    {
        var dal = _wrappers.DomToDal(item);
        await _collection.InsertOneAsync(dal);
        item.Id = dal._id;
        return item;
    }

    public async Task<UserDOM> Update(UserDOM item)
    {
        try
        {
            await _collection.ReplaceOneAsync(u => u._id == item.Id, _wrappers.DomToDal(item));
            return item;
        }
        catch (Exception err)
        {
            throw new ErrorStorages(err);
        }
    }

    public Task<List<UserDOM>> UpdateMany(List<UserDOM> items)
    {
        throw new NotImplementedException();
    }

    public async Task Delete(string id)
    {
        await _collection.DeleteOneAsync(u => u._id == id);
    }

    private FilterDefinition<UserDAL> FilterDomToDal(UserFDOM filters)
    {
        var builder = Builders<UserDAL>.Filter;
        var filter = builder.Empty;

        if (filters.Email != null)
        {
            filter = builder.Eq(u => u.email, filters.Email);
        }

        return filter;
    }
}