using System;
using Library.Domain;
using Library.Data;

namespace Library.Repositories;

public class AuthorRepository : RepositoryBase<Author>,IAuthorRepository
{
    public AuthorRepository(LibraryDbContext context) : base(context)
    {

    }
}