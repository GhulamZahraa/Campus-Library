using CampusLib.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace CampusLib.Data;

public static class SeedData
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        var context = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in new[] { "Student", "Librarian", "Admin" })
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var result = await roleManager.CreateAsync(new IdentityRole(role));
                if (!result.Succeeded)
                    throw new InvalidOperationException("Could not create role " + role + ": " +
                        string.Join("; ", result.Errors.Select(e => e.Description)));
            }
        }

        // Role claims make permissions centrally manageable and are added to users at sign-in.
        await EnsureRoleClaimAsync(roleManager, "Librarian", "permission", "catalog.manage");
        await EnsureRoleClaimAsync(roleManager, "Admin", "permission", "catalog.manage");
        await EnsureRoleClaimAsync(roleManager, "Admin", "permission", "system.manage");

        // Provision the first administrator through environment/user-secrets configuration only.
        // Set CampusLibAdmin__Email and CampusLibAdmin__Password; never commit credentials.
        var configuration = services.GetRequiredService<IConfiguration>();
        var adminEmail = configuration["CampusLibAdmin:Email"];
        var adminPassword = configuration["CampusLibAdmin:Password"];
        if (!string.IsNullOrWhiteSpace(adminEmail) && !string.IsNullOrWhiteSpace(adminPassword))
        {
            await EnsureUserAsync(userManager, new ApplicationUser
            {
                UserName = adminEmail.Trim().ToLowerInvariant(), Email = adminEmail.Trim().ToLowerInvariant(),
                FullName = "CampusLib Administrator", Department = "Administration",
                StudentOrStaffId = "CAMPUS-ADMIN", SemesterOrTitle = "Administrator", EmailConfirmed = true
            }, adminPassword, "Admin");
        }

        var departments = new[]
        {
            new Department { Code = "BSSE", Name = "Bachelor of Science in Software Engineering",
                DegreeTitle = "BS Software Engineering",
                Description = "Focuses on software requirements, design, architecture, development, testing, quality assurance and project management." },
            new Department { Code = "BSCS", Name = "Bachelor of Science in Computer Science",
                DegreeTitle = "BS Computer Science",
                Description = "Covers computing foundations including algorithms, programming languages, systems, theory, data and intelligent computing." },
            new Department { Code = "BSIT", Name = "Bachelor of Science in Information Technology",
                DegreeTitle = "BS Information Technology",
                Description = "Emphasizes applying and managing information systems, networks, databases, infrastructure and technology-enabled services." },
            new Department { Code = "BSAI", Name = "Bachelor of Science in Artificial Intelligence",
                DegreeTitle = "BS Artificial Intelligence",
                Description = "Studies machine learning, intelligent agents, knowledge representation, data-driven modelling and applied AI systems." }
        };

        foreach (var department in departments)
        {
            var existing = await context.Departments.FirstOrDefaultAsync(d => d.Code == department.Code);
            if (existing is null) context.Departments.Add(department);
            else
            {
                existing.Name = department.Name;
                existing.DegreeTitle = department.DegreeTitle;
                existing.Description = department.Description;
            }
        }
        await context.SaveChangesAsync();

        await EnsureUserAsync(userManager, new ApplicationUser
        {
            UserName = "librarian@pucit.edu.pk",
            Email = "librarian@pucit.edu.pk",
            FullName = "CampusLib Librarian",
            Department = "Library",
            StudentOrStaffId = "LIB-STAFF-09",
            SemesterOrTitle = "Librarian",
            EmailConfirmed = true
        }, "Campus@2026", "Librarian");

        await EnsureUserAsync(userManager, new ApplicationUser
        {
            UserName = "student@pucit.edu.pk",
            Email = "student@pucit.edu.pk",
            FullName = "Demo Student",
            Department = "BSSE",
            StudentOrStaffId = "BSEF24M001",
            SemesterOrTitle = "Undergraduate",
            EmailConfirmed = true
        }, "Campus@2026", "Student");

        var categoryNames = new[]
        {
            ("Algorithms", "Data Structures and Algorithms"),
            ("Operating Systems", "Operating Systems"),
            ("Networks", "Computer Networks"),
            ("Databases", "Database Systems"),
            ("Software Engineering", "Software Engineering"),
            ("Artificial Intelligence", "Artificial Intelligence"),
            ("Programming", "Programming")
        };

        foreach (var (name, description) in categoryNames)
        {
            if (!await context.Categories.AnyAsync(c => c.Name == name))
                context.Categories.Add(new Category { Name = name, Wing = "Computing Collection", Description = description });
        }
        await context.SaveChangesAsync();

        var categoryMap = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);
        var books = new[]
        {
            new Book { Title = "Introduction to Algorithms", Author = "Thomas H. Cormen, Charles E. Leiserson, Ronald L. Rivest and Clifford Stein", ISBN = "9780262046305", ShelfCode = "CS-ALG-001", PublishYear = 2022, Pages = 1312, TotalCopies = 5, AvailableCopies = 5, CoverTone = "forest", IsFeatured = true, CategoryId = categoryMap["Algorithms"], Description = "A comprehensive textbook on algorithm design, analysis, data structures, graph algorithms and computational problem solving." },
            new Book { Title = "Operating System Concepts", Author = "Abraham Silberschatz, Peter B. Galvin and Greg Gagne", ISBN = "9781119800361", ShelfCode = "CS-OS-002", PublishYear = 2021, Pages = 744, TotalCopies = 4, AvailableCopies = 4, CoverTone = "sage", IsFeatured = true, CategoryId = categoryMap["Operating Systems"], Description = "A widely used introduction to operating-system principles, processes, memory, storage, security and distributed systems." },
            new Book { Title = "Computer Networking: A Top-Down Approach", Author = "James F. Kurose and Keith W. Ross", ISBN = "9780136681557", ShelfCode = "CS-NET-003", PublishYear = 2021, Pages = 864, TotalCopies = 4, AvailableCopies = 4, CoverTone = "ivory", IsFeatured = true, CategoryId = categoryMap["Networks"], Description = "Explains computer networking through application-layer concepts and progressively develops the underlying network architecture." },
            new Book { Title = "Database System Concepts", Author = "Abraham Silberschatz, Henry F. Korth and S. Sudarshan", ISBN = "9781260084504", ShelfCode = "CS-DB-004", PublishYear = 2019, Pages = 1376, TotalCopies = 4, AvailableCopies = 4, CoverTone = "pine", IsFeatured = true, CategoryId = categoryMap["Databases"], Description = "A core database textbook covering relational models, SQL, database design, transactions, indexing and query processing." },
            new Book { Title = "Software Engineering", Author = "Ian Sommerville", ISBN = "9780133943030", ShelfCode = "SE-ENG-005", PublishYear = 2015, Pages = 816, TotalCopies = 4, AvailableCopies = 4, CoverTone = "forest", IsFeatured = true, CategoryId = categoryMap["Software Engineering"], Description = "Introduces software engineering processes, requirements, architecture, design, testing, evolution and professional practice." },
            new Book { Title = "Clean Code", Author = "Robert C. Martin", ISBN = "9780132350884", ShelfCode = "SE-CODE-006", PublishYear = 2008, Pages = 464, TotalCopies = 3, AvailableCopies = 3, CoverTone = "sage", IsFeatured = true, CategoryId = categoryMap["Programming"], Description = "Practical guidance on readable code, naming, functions, comments, error handling and maintainable software design." },
            new Book { Title = "Artificial Intelligence: A Modern Approach", Author = "Stuart Russell and Peter Norvig", ISBN = "9780134610993", ShelfCode = "AI-CORE-007", PublishYear = 2021, Pages = 1168, TotalCopies = 3, AvailableCopies = 3, CoverTone = "ivory", IsFeatured = true, CategoryId = categoryMap["Artificial Intelligence"], Description = "A broad introduction to intelligent agents, search, reasoning, machine learning, probabilistic models and AI applications." },
            new Book { Title = "Design Patterns: Elements of Reusable Object-Oriented Software", Author = "Erich Gamma, Richard Helm, Ralph Johnson and John Vlissides", ISBN = "9780201633610", ShelfCode = "SE-DES-008", PublishYear = 1994, Pages = 395, TotalCopies = 2, AvailableCopies = 2, CoverTone = "pine", IsFeatured = true, CategoryId = categoryMap["Software Engineering"], Description = "The classic catalogue of object-oriented design patterns and reusable solutions to recurring software design problems." },
            new Book { Title = "Head First Design Patterns", Author = "Eric Freeman, Elisabeth Robson, Bert Bates and Kathy Sierra", ISBN = "9781492078005", ShelfCode = "SE-DES-009", PublishYear = 2020, Pages = 672, TotalCopies = 3, AvailableCopies = 3, CoverTone = "forest", IsFeatured = true, CategoryId = categoryMap["Software Engineering"], Description = "An approachable, example-driven introduction to object-oriented design patterns and their practical use." }
        };

        foreach (var book in books)
        {
            if (!await context.Books.AnyAsync(b => b.ISBN == book.ISBN))
                context.Books.Add(book);
        }
        await context.SaveChangesAsync();

        // Remove the old fictional starter titles from the previous prototype only when
        // no request or issue references them. User-added catalogue records are untouched.
        var obsoletePrototypeTitles = new[]
        {
            "Networks in Computation",
            "Arch & Form: Spatial Principles",
            "Stories of the World",
            "Botanica Cellularis",
            "Systems Architecture with .NET"
        };
        var obsoleteBooks = await context.Books
            .Where(b => obsoletePrototypeTitles.Contains(b.Title))
            .ToListAsync();
        foreach (var obsolete in obsoleteBooks)
        {
            var hasIssues = await context.BookIssues.AnyAsync(i => i.BookId == obsolete.Id);
            var hasRequests = await context.BookRequests.AnyAsync(r => r.BookId == obsolete.Id);
            if (!hasIssues && !hasRequests)
                context.Books.Remove(obsolete);
        }
        await context.SaveChangesAsync();

        // No fake circulation records are inserted; demo accounts can be used to test the real workflow.
    }

    private static async Task EnsureRoleClaimAsync(
        RoleManager<IdentityRole> roleManager, string roleName, string claimType, string claimValue)
    {
        var role = await roleManager.FindByNameAsync(roleName);
        if (role is null) return;
        var claims = await roleManager.GetClaimsAsync(role);
        if (!claims.Any(c => c.Type == claimType && c.Value == claimValue))
        {
            var result = await roleManager.AddClaimAsync(role, new Claim(claimType, claimValue));
            if (!result.Succeeded)
                throw new InvalidOperationException("Could not add permission claim: " +
                    string.Join("; ", result.Errors.Select(e => e.Description)));
        }
    }

    private static async Task<ApplicationUser?> EnsureUserAsync(
        UserManager<ApplicationUser> userManager, ApplicationUser user, string password, string role)
    {
        var existing = await userManager.FindByEmailAsync(user.Email!);
        if (existing is not null)
        {
            if (!await userManager.IsInRoleAsync(existing, role))
            {
                var addRole = await userManager.AddToRoleAsync(existing, role);
                if (!addRole.Succeeded)
                    throw new InvalidOperationException(string.Join("; ", addRole.Errors.Select(e => e.Description)));
            }
            return existing;
        }

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            throw new InvalidOperationException("Could not seed " + user.Email + ": " +
                string.Join("; ", result.Errors.Select(e => e.Description)));

        var roleResult = await userManager.AddToRoleAsync(user, role);
        if (!roleResult.Succeeded)
            throw new InvalidOperationException(string.Join("; ", roleResult.Errors.Select(e => e.Description)));

        return user;
    }
}
