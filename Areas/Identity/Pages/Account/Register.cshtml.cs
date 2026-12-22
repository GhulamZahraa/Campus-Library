using CampusLib.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace CampusLib.Areas.Identity.Pages.Account;

public class RegisterModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly SignInManager<ApplicationUser> _signInManager;

    public RegisterModel(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public static readonly string[] Departments = { "BSSE", "BSCS", "BSIT", "BSAI" };

    public class InputModel
    {
        [Required, StringLength(120), Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, Display(Name = "PUCIT Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required, StringLength(20), Display(Name = "Roll Number")]
        public string StudentOrStaffId { get; set; } = string.Empty;

        [Required, Display(Name = "Department")]
        public string Department { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 8), DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        var email = Input.Email.Trim().ToLowerInvariant();
        var roll = Input.StudentOrStaffId.Trim().ToUpperInvariant();

        if (!PucitEmailHelper.IsValidPucitDomainEmail(email))
            ModelState.AddModelError("Input.Email", "Use your university email ending exactly with @pucit.edu.pk.");

        if (!Departments.Contains(Input.Department, StringComparer.OrdinalIgnoreCase))
            ModelState.AddModelError("Input.Department", "Select one of the available academic departments.");

        // University-style pattern: four-letter programme code, two-digit intake,
        // M/A section and a serial number from 001 to 070.
        if (!Regex.IsMatch(roll, @"^[A-Z]{4}\d{2}[MA](?:00[1-9]|0[1-6]\d|070)$"))
            ModelState.AddModelError("Input.StudentOrStaffId", "Enter a valid roll number, for example BSEF24M001.");

        if (!ModelState.IsValid) return Page();

        if (await _userManager.Users.AnyAsync(u => u.StudentOrStaffId == roll))
        {
            ModelState.AddModelError("Input.StudentOrStaffId", "This roll number is already registered.");
            return Page();
        }

        if (email is "librarian@pucit.edu.pk" or "student@pucit.edu.pk")
        {
            ModelState.AddModelError("Input.Email", "This address is reserved for a seeded demo account. Please sign in.");
            return Page();
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = Input.FullName.Trim(),
            StudentOrStaffId = roll,
            Department = Input.Department.ToUpperInvariant(),
            SemesterOrTitle = "Undergraduate",
            EmailConfirmed = true
        };

        var result = await _userManager.CreateAsync(user, Input.Password);
        if (!result.Succeeded)
        {
            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        var roleResult = await _userManager.AddToRoleAsync(user, "Student");
        if (!roleResult.Succeeded)
        {
            await _userManager.DeleteAsync(user);
            foreach (var error in roleResult.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return Page();
        }

        await _signInManager.SignInAsync(user, isPersistent: false);
        return RedirectToAction("Index", "Student");
    }
}
