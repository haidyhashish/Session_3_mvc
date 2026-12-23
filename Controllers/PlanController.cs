using GymSystem.Models;
using GymSystem.Repositories;
using GymSystem.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymSystem.Controllers;

public class PlanController : Controller
{
    private readonly IGenericRepository<Plan> _plans;
    private readonly IGenericRepository<Membership> _memberships;

    public PlanController(IGenericRepository<Plan> plans, IGenericRepository<Membership> memberships)
    {
        _plans = plans;
        _memberships = memberships;
    }

    public async Task<IActionResult> Index()
    {
        var plans = await _plans.GetAllAsync();
        return View(plans);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _plans.GetByIdAsync(id);

        if (plan is null)
        {
            TempData["ErrorMessage"] = "Plan not found.";
            return RedirectToAction(nameof(Index));
        }

        if (!plan.IsActive)
        {
            TempData["ErrorMessage"] = "Inactive plans can't be edited.";
            return RedirectToAction(nameof(Index));
        }

        var now = DateTime.Now;
        if (await _memberships.AnyAsync(m => m.PlanId == id && m.EndDate > now))
        {
            TempData["ErrorMessage"] = "This plan has active memberships and can't be edited.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.PlanName = plan.Name;

        return View(new PlanEditViewModel
        {
            Id = plan.Id,
            Name = plan.Name,
            Description = plan.Description,
            DurationDays = plan.DurationDays,
            Price = plan.Price
        });
    }
}
