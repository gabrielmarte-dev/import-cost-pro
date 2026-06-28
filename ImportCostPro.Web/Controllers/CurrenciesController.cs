using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.Currencies;

namespace ImportCostPro.Web.Controllers;

public class CurrenciesController : Controller
{
    private readonly ICurrencyService _currencyService;

    public CurrenciesController(ICurrencyService currencyService)
    {
        _currencyService = currencyService;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _currencyService.GetAllAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<CurrencyViewModel>());
        }

        var model = result.Value!.Select(c => new CurrencyViewModel
        {
            Id = c.Id,
            Name = c.Name,
            IsoCode = c.IsoCode,
            Symbol = c.Symbol,
            IsLocalCurrency = c.IsLocalCurrency,
            IsActive = c.IsActive
        }).ToList();

        return View(model);
    }

    public IActionResult Create()
    {
        var emptyModel = new CreateCurrencyViewModel
        {
            Name = string.Empty,
            IsoCode = string.Empty,
            Symbol = string.Empty,
            IsLocalCurrency = false,
            IsActive = true
        };
        return View(emptyModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCurrencyViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new CurrencyDto
        {
            Name = model.Name,
            IsoCode = model.IsoCode,
            Symbol = model.Symbol,
            IsLocalCurrency = model.IsLocalCurrency,
            IsActive = model.IsActive
        };

        var result = await _currencyService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Moneda registrada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _currencyService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new EditCurrencyViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            IsoCode = dto.IsoCode,
            Symbol = dto.Symbol,
            IsLocalCurrency = dto.IsLocalCurrency,
            IsActive = dto.IsActive
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditCurrencyViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid) return View(model);

        var dto = new CurrencyDto
        {
            Id = model.Id,
            Name = model.Name,
            IsoCode = model.IsoCode,
            Symbol = model.Symbol,
            IsLocalCurrency = model.IsLocalCurrency,
            IsActive = model.IsActive
        };

        var result = await _currencyService.UpdateAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Moneda actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _currencyService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var currencyDto = result.Value!;
        var model = new CurrencyViewModel
        {
            Id = currencyDto.Id,
            Name = currencyDto.Name,
            IsoCode = currencyDto.IsoCode,
            Symbol = currencyDto.Symbol,
            IsLocalCurrency = currencyDto.IsLocalCurrency,
            IsActive = currencyDto.IsActive
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _currencyService.DeleteAsync(id);

        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Moneda eliminada exitosamente.";
        return RedirectToAction(nameof(Index));
    }
}