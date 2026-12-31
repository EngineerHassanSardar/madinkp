using MadeInkp.Entities;

namespace MadeInkp.Core.Interfaces;

public interface IRepository<T> where T : BaseEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    bool Update(T entity);
    bool Delete(int id);
}
