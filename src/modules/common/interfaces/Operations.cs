namespace ServerCleanArch.Src.Modules.Common.Interfaces;

public interface IReadOperations<T, TFilter>
{
    public Task<List<T>> GetAll(TFilter filters);
    public Task<T> GetById(string id);
    public Task<long> Count(TFilter filters);
}

public interface IWriteOperations<T>
{
    public Task<T> Create(T item);
    public Task<T> Update(T item);
    public Task<List<T>> UpdateMany(List<T> items);
    public Task Delete(string id);
}