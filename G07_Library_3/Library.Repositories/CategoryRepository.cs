using System;
using Library.Domain;
using Library.Data;
using Library.Repositories.Interfaces;

namespace Library.Repositories;

public class CategoryRepository : RepositoryBase<Category>, ICategoryRepository
{
    public CategoryRepository(LibraryDbContext context) : base(context)
    {
    }
}