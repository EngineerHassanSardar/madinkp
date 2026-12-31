using MadeInkp.Core.Interfaces;
using MadeInkp.Entities;

namespace MadeInkp.Repository;

// Keeps data in memory, so it is lost when the app stops.
// Replace this class with a database repository later; the rest of the app stays the same.
public class InMemoryRepository<T> : IRepository<T> where T : BaseEntity
{
    private readonly List<T> _items = new();
    private readonly object _lock = new();
    private int _lastId;

    public IReadOnlyList<T> GetAll()
    {
        lock (_lock) return _items.ToList();
    }

    public T? GetById(int id)
    {
        lock (_lock) return _items.FirstOrDefault(x => x.Id == id);
    }

    public void Add(T entity)
    {
        lock (_lock)
        {
            entity.Id = ++_lastId;
            _items.Add(entity);
        }
    }

    public bool Update(T entity)
    {
        lock (_lock)
        {
            var index = _items.FindIndex(x => x.Id == entity.Id);
            if (index < 0) return false;
            _items[index] = entity;
            return true;
        }
    }

    public bool Delete(int id)
    {
        lock (_lock) return _items.RemoveAll(x => x.Id == id) > 0;
    }
}
