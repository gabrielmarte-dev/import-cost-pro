using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.Countries;

namespace ImportCostPro.Web.Controllers;

public class CountriesController : Controller
{
    private readonly ICountryService _countryService;

    public CountriesController(ICountryService countryService)
    {
        _countryService = countryService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _countryService.GetAllAsync();

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<CountryViewModel>());
        }

        var model = result.Value!.Select(c => new CountryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode,
            IsActive = c.IsActive
        }).ToList();

        return View(model);
    }

    public IActionResult Create()
    {
        var emptyModel = new CreateCountryViewModel
        {
            Name = string.Empty,
            IsoCode = string.Empty,
            IsActive = true
        };

        return View(emptyModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCountryViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new CountryDto
        {
            Name = model.Name,
            IsoCode = model.IsoCode,
            IsActive = model.IsActive
        };

        var result = await _countryService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "País creado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _countryService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            return NotFound();
        }

        var countryDto = result.Value!;
        var model = new EditCountryViewModel
        {
            Id = countryDto.Id,
            Name = countryDto.Name,
            IsoCode = countryDto.IsoCode,
            IsActive = countryDto.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditCountryViewModel model)
    {
        if (id != model.Id)
        {
            return BadRequest();
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new CountryDto
        {
            Id = model.Id,
            Name = model.Name,
            IsoCode = model.IsoCode,
            IsActive = model.IsActive
        };

        var result = await _countryService.UpdateAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "País actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _countryService.GetByIdAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var countryDto = result.Value!;
        var model = new CountryViewModel
        {
            Id = countryDto.Id,
            Name = countryDto.Name,
            IsoCode = countryDto.IsoCode,
            IsActive = countryDto.IsActive
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _countryService.DeleteAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "País eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}