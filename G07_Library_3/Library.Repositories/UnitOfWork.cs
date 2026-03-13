using Library.Data;
using Library.Domain;
using Library.Repositories.Interfaces;
using System;

namespace Library.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _context;

    private readonly Lazy<IBookRepository> _bookRepository;
    private readonly Lazy<IAuthorRepository> _authorRepository;
    private readonly Lazy<ICategoryRepository> _categoryRepository;
    public UnitOfWork(LibraryDbContext context)
    {
        _context = context;

        _bookRepository = new Lazy<IBookRepository>(() => new BookRepository(_context));
        _authorRepository = new Lazy<IAuthorRepository>(() => new AuthorRepository(_context));
        _categoryRepository = new Lazy<ICategoryRepository>(() => new CategoryRepository(_context));
    }
    public IBookRepository BookRepository => _bookRepository.Value;
    public IAuthorRepository AuthorRepository => _authorRepository.Value; 
    public ICategoryRepository CategoryRepository => _categoryRepository.Value;


    public void SaveChanges()
    {
        _context.SaveChanges();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}
