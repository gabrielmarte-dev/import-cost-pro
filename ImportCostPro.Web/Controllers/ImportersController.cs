using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.Importers;
using ImportCostPro.Application.Extensions;
using ImportCostPro.Application.ViewModels.Countries;

namespace ImportCostPro.Web.Controllers;

public class ImportersController : Controller
{
    private readonly IImporterService _importerService;
    private readonly ICountryService _countryService;

    public ImportersController(IImporterService importerService, ICountryService countryService)
    {
        _importerService = importerService;
        _countryService = countryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _importerService.GetAllAsync();

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<ImporterViewModel>());
        }

        var model = result.Value!.Select(i => new ImporterViewModel
        {
            Id = i.Id,
            BusinessName = i.BusinessName,
            TaxIdentification = i.TaxIdentification,
            Phone = i.Phone,
            Email = i.Email,
            CountryName = i.CountryName,
            IsActive = i.IsActive
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateImporterViewModel
        {
            BusinessName = string.Empty,
            TaxIdentification = string.Empty,
            Phone = string.Empty,
            Email = string.Empty,
            Address = string.Empty,
            IsActive = true,
            CountryId = 0,
            AvailableCountries = await _countryService.ToSelectListAsync()
        };

        return View(model);
    }
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateImporterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCountries = await _countryService.ToSelectListAsync();
            return View(model);
        }

        var dto = new ImporterDto
        {
            BusinessName = model.BusinessName,
            TaxIdentification = model.TaxIdentification,
            Phone = model.Phone,
            Email = model.Email,
            Address = model.Address,
            CountryId = model.CountryId!.Value,
            IsActive = model.IsActive
        };

        var result = await _importerService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableCountries = await _countryService.ToSelectListAsync();
            return View(model);
        }
        TempData["SuccessMessage"] = "Importador registrado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _importerService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new EditImporterViewModel
        {
            Id = dto.Id,
            BusinessName = dto.BusinessName,
            TaxIdentification = dto.TaxIdentification,
            Phone = dto.Phone,
            Email = dto.Email,
            Address = dto.Address,
            CountryId = dto.CountryId,
            IsActive = dto.IsActive,
            AvailableCountries = await _countryService.ToSelectListAsync(dto.CountryId)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditImporterViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            model.AvailableCountries = await _countryService.ToSelectListAsync(model.CountryId);
            return View(model);
        }

        var dto = new ImporterDto
        {
            Id = model.Id,
            BusinessName = model.BusinessName,
            TaxIdentification = model.TaxIdentification,
            Phone = model.Phone,
            Email = model.Email,
            Address = model.Address,
            CountryId = model.CountryId!.Value,
            IsActive = model.IsActive
        };

        var result = await _importerService.UpdateAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableCountries = await _countryService.ToSelectListAsync(model.CountryId);
            return View(model);
        }

        TempData["SuccessMessage"] = "Importador actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _importerService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var i = result.Value!;
        var model = new ImporterViewModel
        {
            Id = i.Id,
            BusinessName = i.BusinessName,
            TaxIdentification = i.TaxIdentification,
            Phone = i.Phone,
            Email = i.Email,
            CountryName = i.CountryName,
            IsActive = i.IsActive
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _importerService.DeleteAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Importador eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}