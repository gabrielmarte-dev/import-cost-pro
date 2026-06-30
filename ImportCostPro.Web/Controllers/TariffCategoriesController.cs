using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.TariffCategories;

namespace ImportCostPro.Web.Controllers;

public class TariffCategoriesController : Controller
{
    private readonly ITariffCategoryService _tariffCategoryService;

    public TariffCategoriesController(ITariffCategoryService tariffCategoryService)
    {
        _tariffCategoryService = tariffCategoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _tariffCategoryService.GetAllAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<TariffCategoryViewModel>());
        }

        var model = result.Value!.Select(tc => new TariffCategoryViewModel
        {
            Id = tc.Id,
            TariffCode = tc.TariffCode,
            Description = tc.Description,
            TariffPercentage = tc.TariffPercentage,
            AppliesITBIS = tc.AppliesITBIS,
            AppliesSelectiveTax = tc.AppliesSelectiveTax,
            SelectiveTaxPercentage = tc.SelectiveTaxPercentage,
            IsActive = tc.IsActive
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public IActionResult Create()
    {
        var emptyModel = new CreateTariffCategoryViewModel
        {
            TariffCode = string.Empty,
            Description = string.Empty,
            TariffPercentage = 0.00m,
            AppliesITBIS = false,
            AppliesSelectiveTax = false,
            SelectiveTaxPercentage = 0.00m,
            IsActive = true
        };
        return View(emptyModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateTariffCategoryViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new TariffCategoryDto
        {
            TariffCode = model.TariffCode,
            Description = model.Description,
            TariffPercentage = model.TariffPercentage,
            AppliesITBIS = model.AppliesITBIS,
            AppliesSelectiveTax = model.AppliesSelectiveTax,
            SelectiveTaxPercentage = model.SelectiveTaxPercentage,
            IsActive = model.IsActive
        };

        var result = await _tariffCategoryService.AddAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Categoría arancelaria registrada de forma exitosa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _tariffCategoryService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var hasDependencies = await _tariffCategoryService.HasDependenciesAsync(id);
        
        var model = new EditTariffCategoryViewModel
        {
            Id = dto.Id,
            TariffCode = dto.TariffCode,
            Description = dto.Description,
            TariffPercentage = dto.TariffPercentage,
            AppliesITBIS = dto.AppliesITBIS,
            AppliesSelectiveTax = dto.AppliesSelectiveTax,
            SelectiveTaxPercentage = dto.SelectiveTaxPercentage,
            IsActive = dto.IsActive,
            HasDependencies = hasDependencies
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditTariffCategoryViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var dto = new TariffCategoryDto
        {
            Id = model.Id,
            TariffCode = model.TariffCode,
            Description = model.Description,
            TariffPercentage = model.TariffPercentage,
            AppliesITBIS = model.AppliesITBIS,
            AppliesSelectiveTax = model.AppliesSelectiveTax,
            SelectiveTaxPercentage = model.SelectiveTaxPercentage,
            IsActive = model.IsActive
        };

        var result = await _tariffCategoryService.UpdateAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Categoría arancelaria modificada de forma exitosa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _tariffCategoryService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var tc = result.Value!;
        var model = new TariffCategoryViewModel
        {
            Id = tc.Id,
            TariffCode = tc.TariffCode,
            Description = tc.Description,
            TariffPercentage = tc.TariffPercentage,
            AppliesITBIS = tc.AppliesITBIS,
            AppliesSelectiveTax = tc.AppliesSelectiveTax,
            SelectiveTaxPercentage = tc.SelectiveTaxPercentage,
            IsActive = tc.IsActive
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _tariffCategoryService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Categoría arancelaria removida de forma exitosa.";
        return RedirectToAction(nameof(Index));
    }
}