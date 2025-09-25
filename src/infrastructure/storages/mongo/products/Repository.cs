using MongoDB.Bson;
using MongoDB.Driver;
using ServerCleanArch.Src.Modules.Common.Dto.Errors;
using ServerCleanArch.Src.Modules.Products.Domain.Entities;
using ServerCleanArch.Src.Modules.Products.Domain.Repository;

public class ProductMongoReposotiry : IProductRepository
{
    private readonly ProductWrappers _wrappers = new ProductWrappers();
    private readonly IMongoCollection<ProductDAL> _collection;

    public ProductMongoReposotiry()
    {
        _collection = MongoClient.DB.GetCollection<ProductDAL>("products");
    }

    public async Task<long> Count(ProductFDOM filters)
    {
        return await _collection.CountDocumentsAsync(FilterDomToDal(filters));
    }

    public async Task<List<ProductDOM>> GetAll(ProductFDOM filters)
    {
        var products = await _collection.Find(FilterDomToDal(filters)).ToListAsync();
        return products.Select(_wrappers.DalToDom).ToList();
    }

    public async Task<ProductDOM> GetById(string id)
    {
        try
        {
            var product = await _collection.Find(p => p._id == id).FirstOrDefaultAsync();
            if (product == null) throw new ErrorResourceNotFound($"Product with id {id}, not exist");
            return _wrappers.DalToDom(product);
        }
        catch (FormatException)
        {
            throw new ErrorStorages(new Exception($"Product with id {id}, not exist"));
        }
        catch (Exception err)
        {
            throw new ErrorStorages(err);
        }
    }

    public async Task<ProductDOM> Create(ProductDOM item)
    {
        var dal = _wrappers.DomToDal(item);
        await _collection.InsertOneAsync(dal);
        item.Id = dal._id;
        return item;
    }

    public async Task<ProductDOM> Update(ProductDOM item)
    {
        try
        {
            await _collection.ReplaceOneAsync(p => p._id == item.Id, _wrappers.DomToDal(item));
            return item;
        }
        catch (Exception err)
        {
            throw new ErrorStorages(err);
        }
    }


    public async Task<List<ProductDOM>> UpdateMany(List<ProductDOM> items)
    {
        try
        {
            var operations = new List<WriteModel<ProductDAL>>();
            foreach (var product in items)
            {
                var filter = Builders<ProductDAL>.Filter.Eq(p => p._id, product.Id);
                operations.Add(new ReplaceOneModel<ProductDAL>(filter, _wrappers.DomToDal(product)));
            }
            await _collection.BulkWriteAsync(operations);
            return items;
        }
        catch (Exception err)
        {
            throw new ErrorStorages(err);
        }
    }

    public async Task Delete(string id)
    {
        await _collection.DeleteOneAsync(p => p._id == id);
    }

    private FilterDefinition<ProductDAL> FilterDomToDal(ProductFDOM filters)
    {
        var builder = Builders<ProductDAL>.Filter;
        var filter = builder.Empty;

        if (filters.Name != null)
        {
            filter &= builder.Regex(p => p.name, new BsonRegularExpression(filters.Name, "i"));
        }

        if (filters.Price != null)
        {
            filter &= builder.Lte(p => p.price, filters.Price);
        }

        if (filters.Ids != null)
        {
            filter &= builder.In(p => p._id, filters.Ids);
        }

        return filter;
    }
}