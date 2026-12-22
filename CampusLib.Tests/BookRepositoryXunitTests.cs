using CampusLib.Data;
using CampusLib.Models;
using CampusLib.Models.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace CampusLib.Tests;

public class BookRepositoryXunitTests
{
    private static async Task<(ApplicationDbContext Db, BookRepository Repository)> CreateAsync()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase($"CampusLib-xunit-{Guid.NewGuid()}").Options;
        var db = new ApplicationDbContext(options);
        await db.Database.EnsureCreatedAsync();
        var category = new Category { Name = "Software Engineering", Wing = "Computing" };
        db.Categories.Add(category);
        await db.SaveChangesAsync();
        db.Books.AddRange(
            new Book { Title = "Clean Code", Author = "Robert Martin", ISBN = "9780132350884", ShelfCode = "SE-01", CategoryId = category.Id, TotalCopies = 3, AvailableCopies = 2 },
            new Book { Title = "Algorithms", Author = "Cormen", ISBN = "9780262046305", ShelfCode = "CS-01", CategoryId = category.Id, TotalCopies = 2, AvailableCopies = 0 });
        await db.SaveChangesAsync();
        return (db, new BookRepository(db));
    }

    [Fact]
    public async Task GetAllAsync_SearchesTitleAndAuthor()
    {
        var (db, repository) = await CreateAsync();
        await using (db)
        {
            var result = await repository.GetAllAsync("clean");
            Assert.Single(result);
            Assert.Equal("Clean Code", result[0].Title);
        }
    }

    [Fact]
    public async Task GetAllAsync_AvailableOnlyExcludesOutOfStockBooks()
    {
        var (db, repository) = await CreateAsync();
        await using (db)
        {
            var result = await repository.GetAllAsync(availableOnly: true);
            Assert.Single(result);
            Assert.All(result, book => Assert.True(book.AvailableCopies > 0));
        }
    }
}
