using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.ViewModels.TaxConfigurations;
using Microsoft.AspNetCore.Mvc;

namespace ImportCostPro.Web.Controllers;

public class TaxConfigurationsController : Controller
{
    private readonly ITaxConfigurationService _taxConfigurationService;

    public TaxConfigurationsController(ITaxConfigurationService taxConfigurationService)
    {
        _taxConfigurationService = taxConfigurationService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _taxConfigurationService.GetConfigurationAsync();
        if (!result.IsSuccess || result.Value == null)
        {
            TempData["ErrorMessage"] = result.ErrorMessage ?? "Error al obtener la configuración.";
            return View(new TaxConfigurationViewModel());
        }

        var viewModel = new TaxConfigurationViewModel
        {
            Id = result.Value.Id,
            GeneralITBISPercentage = result.Value.GeneralITBISPercentage,
            CustomsServiceRatePercentage = result.Value.CustomsServiceRatePercentage
        };
        
        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(TaxConfigurationViewModel viewModel)
    {
        if (!ModelState.IsValid)
        {
            return View(viewModel);
        }

        var dto = new TaxConfigurationDto
        {
            Id = viewModel.Id,
            GeneralITBISPercentage = viewModel.GeneralITBISPercentage,
            CustomsServiceRatePercentage = viewModel.CustomsServiceRatePercentage
        };
        
        var result = await _taxConfigurationService.SaveConfigurationAsync(dto);

        if (result.IsSuccess)
        {
            TempData["SuccessMessage"] = "La configuración de impuestos se ha guardado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        TempData["ErrorMessage"] = result.ErrorMessage;
        return View(viewModel);
    }
}

