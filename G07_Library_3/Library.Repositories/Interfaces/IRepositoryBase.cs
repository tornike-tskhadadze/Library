using System;

namespace Library.Repositories.Interfaces;

public interface IRepositoryBase<T> where T : class
{
    IEnumerable<T> GetAll();
    T? GetById(int id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
