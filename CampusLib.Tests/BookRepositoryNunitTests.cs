using CampusLib.Data;
using CampusLib.Models;
using CampusLib.Models.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace CampusLib.Tests;

[TestFixture]
public class BookRepositoryNunitTests
{
    [Test]
    public async Task GetByIdAsync_ReturnsMatchingBook()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"CampusLib-nunit-{Guid.NewGuid()}").Options;
        await using var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var category = new Category { Name = "Databases", Wing = "Computing" };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        var book = new Book { Title = "Database System Concepts", Author = "Silberschatz", ISBN = "9781260084504", ShelfCode = "DB-01", CategoryId = category.Id };
        db.Books.Add(book);
        await db.SaveChangesAsync();

        var repository = new BookRepository(db);
        var result = await repository.GetByIdAsync(book.Id);

        Assert.That(result, Is.Not.Null);
        Assert.That(result!.Title, Is.EqualTo("Database System Concepts"));
    }
}
