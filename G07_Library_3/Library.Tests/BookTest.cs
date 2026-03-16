using Library.Domain;
using Library.Repositories;

namespace Library.Tests;

[TestFixture]
public class BookRepositoryTests : RepositoryTestBase
{
    [Test]
    public void Add_ShouldAddBook()
    {
        var category = new Category { Name = "Programming", Description = "Books about coding" };
        _unitOfWork.CategoryRepository.Add(category);
        _unitOfWork.SaveChanges();

        var book = new Book
        {
            Title = "Clean Code",
            Price = 40,
            Category = category
        };

        _unitOfWork.BookRepository.Add(book);
        _unitOfWork.SaveChanges();

        var result = _context.Books.FirstOrDefault();

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Clean Code"));
    }

    [Test]
    public void GetAll_ShouldReturnAllBooks()
    {
        var category = new Category { Name = "Sci-fi" };
        _unitOfWork.CategoryRepository.Add(category);

        _unitOfWork.BookRepository.Add(new Book { Title = "Fahrenheit 451", Price = 10, Category = category });
        _unitOfWork.BookRepository.Add(new Book { Title = "Dune", Price = 20, Category = category });

        _unitOfWork.SaveChanges();

        var books = _unitOfWork.BookRepository.GetAll().ToList();

        Assert.That(books.Count, Is.EqualTo(2));
    }

    [Test]
    public void GetById_ShouldReturnBook_WhenBookExists()
    {
        var category = new Category { Name = "Drama" };
        _unitOfWork.CategoryRepository.Add(category);
        _unitOfWork.SaveChanges();

        var book = new Book
        {
            Title = "Crime and Punishment",
            Price = 50,
            Category = category
        };

        _unitOfWork.BookRepository.Add(book);
        _unitOfWork.SaveChanges();

        var result = _unitOfWork.BookRepository.GetById(book.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Crime and Punishment"));
    }

    [Test]
    public void GetById_ShouldReturnNull_WhenBookDoesNotExist()
    {
        var result = _unitOfWork.BookRepository.GetById(999);

        Assert.That(result, Is.Null);
    }

    [Test]
    public void Update_ShouldModifyBook()
    {
        var category = new Category { Name = "Programming" };
        _unitOfWork.CategoryRepository.Add(category);
        _unitOfWork.SaveChanges();

        var book = new Book
        {
            Title = "Old Title",
            Price = 20,
            Category = category
        };

        _unitOfWork.BookRepository.Add(book);
        _unitOfWork.SaveChanges();

        book.Title = "New Title";

        _unitOfWork.BookRepository.Update(book);
        _unitOfWork.SaveChanges();

        var result = _context.Books.First();

        Assert.That(result.Title, Is.EqualTo("New Title"));
    }

    [Test]
    public void Delete_ShouldRemoveBook()
    {
        var category = new Category { Name = "Programming" };
        _unitOfWork.CategoryRepository.Add(category);
        _unitOfWork.SaveChanges();

        var book = new Book
        {
            Title = "Delete Me",
            Price = 10,
            Category = category
        };

        _unitOfWork.BookRepository.Add(book);
        _unitOfWork.SaveChanges();

        _unitOfWork.BookRepository.Delete(book);
        _unitOfWork.SaveChanges();

        var result = _context.Books.FirstOrDefault();

        Assert.That(result, Is.Null);
    }
}