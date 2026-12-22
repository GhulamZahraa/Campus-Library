using System.ComponentModel.DataAnnotations;

namespace CampusLib.Models;

public class Department
{
    public int Id { get; set; }

    [Required, StringLength(12)]
    public string Code { get; set; } = string.Empty;

    [Required, StringLength(160)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(600)]
    public string Description { get; set; } = string.Empty;

    [StringLength(40)]
    public string DegreeTitle { get; set; } = "Undergraduate";
}
