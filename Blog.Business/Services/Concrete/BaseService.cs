using System.Linq.Expressions;
using Blog.Business.Services.Abstract;
using Blog.DataAccess.Repositories;

namespace Blog.Business.Services.Concrete;

public class BaseService<T>: IBaseService<T> where T: class
{
    private readonly IGenericRepository<T> _repository;

    public BaseService(IGenericRepository<T> repository)
    {
        _repository = repository;
    }
    public async Task<T?> GetByIdAsync(Guid id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<T>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<T> AddAsync(T entity)
    {
        await _repository.AddAsync(entity);
        await _repository.SaveAsync();
        return entity;
    }

    public async Task<T> UpdateAsync(T entity)
    {
        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<IEnumerable<T>> GetByFilter(Expression<Func<T, bool>> filter)
    {
        return await _repository.GetByFilter(filter);
    }

    public async Task<T?> Find(Expression<Func<T, bool>> where)
    {
        return await _repository.Find(where);
    }
}