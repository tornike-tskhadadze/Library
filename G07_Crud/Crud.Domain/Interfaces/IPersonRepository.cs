using Crud.Domain.Entities;
namespace Crud.Domain.Interfaces;

public interface IPersonRepository
{
    IEnumerable<Person> GetAll();
    Person? GetById(int id);
    void Add(Person entity);
    void Update(Person entity);
    void Delete(Person entity);
    void SaveChanges();
}
