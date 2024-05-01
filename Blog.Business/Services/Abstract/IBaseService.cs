using System.Linq.Expressions;

namespace Blog.Business.Services.Abstract;

public interface IBaseService<T> where T: class
{
    Task<T?> GetByIdAsync(Guid id);
    Task<IEnumerable<T>> GetAllAsync();
    Task<T> AddAsync(T entity);
    Task<T> UpdateAsync(T entity);
    Task<bool> DeleteAsync(Guid id);
    Task<IEnumerable<T>> GetByFilter(Expression<Func<T, bool>> filter);
    Task<T?> Find(Expression<Func<T, bool>> where);
}