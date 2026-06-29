using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.ExchangeRates;
using ImportCostPro.Application.ViewModels.Currencies;
using ImportCostPro.Application.Extensions;

namespace ImportCostPro.Web.Controllers;

public class ExchangeRatesController : Controller
{
    private readonly IExchangeRateService _rateService;
    private readonly ICurrencyService _currencyService;

    public ExchangeRatesController(IExchangeRateService rateService, ICurrencyService currencyService)
    {
        _rateService = rateService;
        _currencyService = currencyService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _rateService.GetAllAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<ExchangeRateViewModel>());
        }

        var model = result.Value!.Select(r => new ExchangeRateViewModel
        {
            Id = r.Id,
            SourceCurrencyIsoCode = r.SourceCurrencyIsoCode,
            TargetCurrencyIsoCode = r.TargetCurrencyIsoCode,
            RateValue = r.RateValue,
            EffectiveDate = r.EffectiveDate,
            IsActive = r.IsActive,
            IsUsedInCalculation = r.IsUsedInCalculation
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateExchangeRateViewModel
        {
            SourceCurrencyId = 0,
            TargetCurrencyId = 0,
            RateValue = 0.00m,
            EffectiveDate = DateOnly.FromDateTime(DateTime.Today),
            IsActive = true,
            AvailableSourceCurrencies = await _currencyService.ToSelectListAsync(),
            AvailableTargetCurrencies = await _currencyService.ToSelectListAsync()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateExchangeRateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableSourceCurrencies = await _currencyService.ToSelectListAsync();
            model.AvailableTargetCurrencies = await _currencyService.ToSelectListAsync();
            return View(model);
        }

        var dto = new ExchangeRateDto
        {
            SourceCurrencyId = model.SourceCurrencyId,
            TargetCurrencyId = model.TargetCurrencyId,
            RateValue = model.RateValue,
            EffectiveDate = model.EffectiveDate,
            IsActive = model.IsActive
        };
        var result = await _rateService.AddAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableSourceCurrencies = await _currencyService.ToSelectListAsync();
            model.AvailableTargetCurrencies = await _currencyService.ToSelectListAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Tasa de cambio registrada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _rateService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new EditExchangeRateViewModel
        {
            Id = dto.Id,
            SourceCurrencyId = dto.SourceCurrencyId,
            TargetCurrencyId = dto.TargetCurrencyId,
            RateValue = dto.RateValue,
            EffectiveDate = dto.EffectiveDate,
            IsActive = dto.IsActive,
            IsUsedInCalculation = dto.IsUsedInCalculation,
            AvailableSourceCurrencies = await _currencyService.ToSelectListAsync(dto.SourceCurrencyId),
            AvailableTargetCurrencies = await _currencyService.ToSelectListAsync(dto.TargetCurrencyId)
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditExchangeRateViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            model.AvailableSourceCurrencies = await _currencyService.ToSelectListAsync(model.SourceCurrencyId);
            model.AvailableTargetCurrencies = await _currencyService.ToSelectListAsync(model.TargetCurrencyId);
            return View(model);
        }

        var dto = new ExchangeRateDto
        {
            Id = model.Id,
            SourceCurrencyId = model.SourceCurrencyId,
            TargetCurrencyId = model.TargetCurrencyId,
            RateValue = model.RateValue,
            EffectiveDate = model.EffectiveDate,
            IsActive = model.IsActive
        };
        var result = await _rateService.UpdateAsync(dto);

        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableSourceCurrencies = await _currencyService.ToSelectListAsync(model.SourceCurrencyId);
            model.AvailableTargetCurrencies = await _currencyService.ToSelectListAsync(model.TargetCurrencyId);
            return View(model);
        }

        TempData["SuccessMessage"] = "Tasa de cambio actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _rateService.GetByIdAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var r = result.Value!;
        var model = new ExchangeRateViewModel
        {
            Id = r.Id,
            SourceCurrencyIsoCode = r.SourceCurrencyIsoCode,
            TargetCurrencyIsoCode = r.TargetCurrencyIsoCode,
            RateValue = r.RateValue,
            EffectiveDate = r.EffectiveDate,
            IsActive = r.IsActive,
            IsUsedInCalculation = r.IsUsedInCalculation
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _rateService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Registro de tasa eliminado del historial.";
        return RedirectToAction(nameof(Index));
    }
}