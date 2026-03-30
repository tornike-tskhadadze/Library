using Crud.Domain.Entities;
using Crud.Domain.Interfaces;
using Crud.Repository.Database;
using Microsoft.EntityFrameworkCore;

namespace Crud.Repository;

public sealed class PersonRepository : IPersonRepository
{
    private readonly PersonDbContext _context;
    private readonly DbSet<Person> _dbSet;
    public PersonRepository(PersonDbContext context)
    {
        _context = context;
        _dbSet = context.Set<Person>();
    }

    public IEnumerable<Person> GetAll()
    {
        return _dbSet.AsNoTracking().Include(p => p.Documents).ToList();
    }

    public Person? GetById(int id)
    {
        return _dbSet.Find(id);
    }

    public void Add(Person entity)
    {
        if (entity == null)throw new ArgumentNullException(nameof(entity));
        _dbSet.Add(entity);
    }

    public void Update(Person entity)
    {
        _dbSet.Update(entity);
    }

    //public void Delete(Person entity)
    //{
    //    _dbSet.Remove(entity);
    //}
    public void Delete(Person entity)
    {
        if (entity == null) throw new ArgumentNullException(nameof(entity));

        var existing = _dbSet.Find(entity.Id);

        if (existing == null) throw new InvalidOperationException("Person not found");

        _dbSet.Remove(existing);
    }

    public void Save()
    {
        _context.SaveChanges();
    }
}