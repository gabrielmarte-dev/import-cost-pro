using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.Suppliers;
using ImportCostPro.Application.Extensions;

namespace ImportCostPro.Web.Controllers;

public class SuppliersController : Controller
{
    private readonly ISupplierService _supplierService;
    private readonly ICountryService _countryService;
    private readonly ICurrencyService _currencyService;

    public SuppliersController(ISupplierService supplierService, ICountryService countryService, ICurrencyService currencyService)
    {
        _supplierService = supplierService;
        _countryService = countryService;
        _currencyService = currencyService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _supplierService.GetAllAsync();

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<SupplierViewModel>());
        }

        var model = result.Value!.Select(s => new SupplierViewModel
        {
            Id = s.Id,
            Name = s.Name,
            CountryName = s.CountryName,
            Email = s.Email,
            Phone = s.Phone,
            MainCurrencyName = s.CurrencyName,
            IsActive = s.IsActive
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateSupplierViewModel
        {
            Name = string.Empty,
            Phone = string.Empty,
            Email = string.Empty,
            IsActive = true,
            CountryId = 0,
            MainCurrencyId = 0,
            AvailableCountries = await _countryService.ToSelectListAsync(),
            AvailableCurrencies = await _currencyService.ToSelectListAsync()
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateSupplierViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCountries = await _countryService.ToSelectListAsync();
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync();
            return View(model);
        }

        var dto = new SupplierDto
        {
            Name = model.Name,
            CountryId = model.CountryId!.Value,
            Email = model.Email,
            Phone = model.Phone,
            CurrencyId = model.MainCurrencyId!.Value,
            IsActive = model.IsActive
        };

        var result = await _supplierService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableCountries = await _countryService.ToSelectListAsync();
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Proveedor registrado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _supplierService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new EditSupplierViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            Phone = dto.Phone,
            Email = dto.Email,
            CountryId = dto.CountryId,
            MainCurrencyId = dto.CurrencyId,
            IsActive = dto.IsActive,
            AvailableCountries = await _countryService.ToSelectListAsync(dto.CountryId),
            AvailableCurrencies = await _currencyService.ToSelectListAsync(dto.CurrencyId)
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditSupplierViewModel model)
    {
        if (id != model.Id) return BadRequest();

        if (!ModelState.IsValid)
        {
            model.AvailableCountries = await _countryService.ToSelectListAsync(model.CountryId);
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.MainCurrencyId);
            return View(model);
        }

        var dto = new SupplierDto
        {
            Id = model.Id,
            Name = model.Name,
            CountryId = model.CountryId!.Value,
            Email = model.Email,
            Phone = model.Phone,
            CurrencyId = model.MainCurrencyId!.Value,
            IsActive = model.IsActive
        };

        var result = await _supplierService.UpdateAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableCountries = await _countryService.ToSelectListAsync(model.CountryId);
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.MainCurrencyId);
            return View(model);
        }

        TempData["SuccessMessage"] = "Proveedor actualizado exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _supplierService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var s = result.Value!;
        var model = new SupplierViewModel
        {
            Id = s.Id,
            Name = s.Name,
            CountryName = s.CountryName,
            Email = s.Email,
            Phone = s.Phone,
            MainCurrencyName = s.CurrencyName,
            IsActive = s.IsActive
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _supplierService.DeleteAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Proveedor eliminado exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}