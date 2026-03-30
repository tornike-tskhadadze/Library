using Crud.Domain.Entities;
using Crud.Domain.Interfaces;
using Crud.Repository;
using Crud.Repository.Database;
using Microsoft.EntityFrameworkCore;


namespace Crud.Tests;

public class PersonRepositoryTests
{
    private PersonDbContext _context;
    private IPersonRepository _repository;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<PersonDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new PersonDbContext(options);
        _context.Database.EnsureCreated();

        _repository = new PersonRepository(_context);
    }

    [TearDown]
    public void TearDown()
    {
        _context.Dispose();
    }

    [Test]
    public void TestInsertPerson_ShouldInsert()
    {
        // Arrange
        var person = new Person
        {
            FirstName = "John",
            LastName = "Doe",
            DateOfBirth = new DateTime(1990, 1, 1)
        };

        // Act
        _repository.Add(person);
        _repository.Save();

        // Assert
        var inserted = _repository.GetById(person.Id);
        Assert.That(inserted, Is.Not.Null);
        Assert.That(inserted!.FirstName, Is.EqualTo("John"));
        Assert.That(inserted.LastName, Is.EqualTo("Doe"));
    }

    [Test]
    public void TestInsertPerson_ShouldNotInsert()
    {
        Person? person = null;

        Assert.Throws<ArgumentNullException>(() =>
        {
            _repository.Add(person!);
            _repository.Save();
        });
    }


    [Test]
    public void TestUpdatePerson_ShouldUpdate()
    {
        var person = new Person
        {
            FirstName = "Alice",
            LastName = "Smith",
            DateOfBirth = new DateTime(1985, 5, 5)
        };
        _repository.Add(person);
        _repository.Save();

        person.LastName = "Johnson";
        _repository.Update(person);
        _repository.Save();

        var updated = _repository.GetById(person.Id);
        Assert.That(updated, Is.Not.Null);
        Assert.That(updated!.LastName, Is.EqualTo("Johnson"));
    }

    [Test]
    public void TestUpdatePerson_ShouldNotUpdate()
    {
        var person = new Person
        {
            Id = 999,
            FirstName = "Ghost",
            LastName = "User",
            DateOfBirth = DateTime.Now
        };

        Assert.Throws<DbUpdateConcurrencyException>(() =>
        {
            _repository.Update(person);
            _repository.Save();
        });
    }


    [Test]
    public void TestDeletePerson_ShouldDelete()
    {
        var person = new Person
        {
            FirstName = "Bob",
            LastName = "Brown",
            DateOfBirth = new DateTime(1975, 3, 3)
        };
        _repository.Add(person);
        _repository.Save();

        _repository.Delete(person);
        _repository.Save();

        var deleted = _repository.GetById(person.Id);
        Assert.That(deleted, Is.Null);
    }


    [Test]
    public void TestDeletePerson_ShouldNotDelete()
    {
        var person = new Person
        {
            Id = 999,
            FirstName = "Phantom",
            LastName = "User",
            DateOfBirth = DateTime.Now
        };

        Assert.Throws<InvalidOperationException>(() =>
        {
            _repository.Delete(person);
            _repository.Save();
        });
    }
}