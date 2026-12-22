using CampusLib.Data;
using CampusLib.Models;
using CampusLib.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CampusLib.Controllers;

[Authorize(Policy = "SystemManagement")]
public class AdminController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly UserManager<ApplicationUser> _users;

    public AdminController(ApplicationDbContext db, UserManager<ApplicationUser> users)
    {
        _db = db;
        _users = users;
    }

    public async Task<IActionResult> Index()
    {
        var allUsers = await _users.Users.OrderBy(u => u.FullName).ToListAsync();
        var items = new List<UserRoleItem>();
        foreach (var user in allUsers)
        {
            var roles = await _users.GetRolesAsync(user);
            items.Add(new UserRoleItem
            {
                Id = user.Id, FullName = user.FullName, Email = user.Email ?? "",
                Department = user.Department, StudentOrStaffId = user.StudentOrStaffId,
                Role = roles.FirstOrDefault() ?? "Unassigned", IsActive = user.IsActive
            });
        }

        ViewBag.TotalBooks = await _db.Books.CountAsync();
        ViewBag.TotalCopies = await _db.Books.SumAsync(b => (int?)b.TotalCopies) ?? 0;
        ViewBag.PendingRequests = await _db.BookRequests.CountAsync(r => r.Status == RequestStatus.Pending);
        ViewBag.ActiveLoans = await _db.BookIssues.CountAsync(i => i.Status != IssueStatus.Returned);
        var vm = new AdminDashboardViewModel
        {
            Users = items,
            Categories = await _db.Categories.Include(c => c.Books).OrderBy(c => c.Name).ToListAsync(),
            TotalLoans = await _db.BookIssues.CountAsync()
        };
        return View(vm);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleUser(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (user.Id == _users.GetUserId(User))
        {
            TempData["StatusMessage"] = "You cannot deactivate your own administrator account.";
            return RedirectToAction(nameof(Index));
        }

        user.IsActive = !user.IsActive;
        var update = await _users.UpdateAsync(user);
        if (update.Succeeded && !user.IsActive)
            await _users.UpdateSecurityStampAsync(user);
        if (!update.Succeeded)
        {
            TempData["StatusMessage"] = string.Join(" ", update.Errors.Select(e => e.Description));
            return RedirectToAction(nameof(Index));
        }
        TempData["StatusMessage"] = $"{user.FullName} is now {(user.IsActive ? "active" : "inactive")}.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteUser(string id)
    {
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (user.Id == _users.GetUserId(User))
        {
            TempData["StatusMessage"] = "You cannot delete your own administrator account.";
            return RedirectToAction(nameof(Index));
        }
        var hasRequests = await _db.BookRequests.AnyAsync(r => r.UserId == id);
        var hasLoans = await _db.BookIssues.AnyAsync(i => i.UserId == id);
        if (hasRequests || hasLoans)
        {
            TempData["StatusMessage"] = "This account has circulation history. Deactivate it instead so library records remain intact.";
            return RedirectToAction(nameof(Index));
        }
        var result = await _users.DeleteAsync(user);
        TempData["StatusMessage"] = result.Succeeded ? $"{user.FullName} was deleted." : string.Join(" ", result.Errors.Select(e => e.Description));
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ChangeRole(string id, string role)
    {
        if (!new[] { "Student", "Librarian", "Admin" }.Contains(role)) return BadRequest();
        var user = await _users.FindByIdAsync(id);
        if (user is null) return NotFound();
        if (user.Id == _users.GetUserId(User) && role != "Admin")
        {
            TempData["StatusMessage"] = "You cannot remove your own administrator role.";
            return RedirectToAction(nameof(Index));
        }
        var currentRoles = await _users.GetRolesAsync(user);
        var remove = await _users.RemoveFromRolesAsync(user, currentRoles);
        if (!remove.Succeeded) return BadRequest(string.Join("; ", remove.Errors.Select(e => e.Description)));
        var add = await _users.AddToRoleAsync(user, role);
        if (!add.Succeeded) return BadRequest(string.Join("; ", add.Errors.Select(e => e.Description)));
        await _users.UpdateSecurityStampAsync(user);
        TempData["StatusMessage"] = $"Role updated for {user.FullName}.";
        return RedirectToAction(nameof(Index));
    }
}
