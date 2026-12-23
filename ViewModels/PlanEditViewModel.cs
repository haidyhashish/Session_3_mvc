using System.ComponentModel.DataAnnotations;

namespace GymSystem.ViewModels;

public class PlanEditViewModel
{
    public int Id { get; set; }

    [Display(Name = "Plan name")]
    public string Name { get; set; } = null!;

    [Required, StringLength(200)]
    public string Description { get; set; } = null!;

    [Display(Name = "Duration (days)")]
    [Range(1, 365)]
    public int DurationDays { get; set; }

    [Display(Name = "Price (EGP)")]
    [Range(1, 99999999)]
    public decimal Price { get; set; }
}
