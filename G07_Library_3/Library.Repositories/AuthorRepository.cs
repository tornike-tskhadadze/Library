using System;
using Library.Domain;
using Library.Data;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public class AuthorRepository : RepositoryBase<Author>,IAuthorRepository
{
    public AuthorRepository(LibraryDbContext context) : base(context)
    {

    }
}