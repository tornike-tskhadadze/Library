using Library.Data;
using Library.Domain;
using Library.Repositories.Interfaces;
namespace Library.Repositories;

public class BookRepository : RepositoryBase<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {

    }
}