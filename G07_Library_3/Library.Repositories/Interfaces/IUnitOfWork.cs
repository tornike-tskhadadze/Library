using System;
using Library.Domain;
namespace Library.Repositories.Interfaces;

public interface IUnitOfWork:IDisposable
{
    IBookRepository BookRepository { get; }
    IAuthorRepository AuthorRepository { get; }
    ICategoryRepository CategoryRepository { get; }
    void SaveChanges();
}
