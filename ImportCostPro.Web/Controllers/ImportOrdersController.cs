using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.ImportOrders;
using ImportCostPro.Application.ViewModels.Countries;
using ImportCostPro.Application.ViewModels.TariffCategories;
using ImportCostPro.Application.Extensions;
using ImportCostPro.Application.ViewModels.Importers;
using ImportCostPro.Application.ViewModels.Suppliers;
using ImportCostPro.Application.ViewModels.Currencies;
using ImportCostPro.Persistence.Enums;
using ImportCostPro.Application.ViewModels.OrderProducts;

namespace ImportCostPro.Web.Controllers;

public class ImportOrdersController : Controller
{
    private readonly IImportOrderService _importOrderService;
    private readonly IImporterService _importerService;
    private readonly ISupplierService _supplierService;
    private readonly ICurrencyService _currencyService;
    private readonly ILandedCostService _landedCostService;
    private readonly ICountryService _countryService;

    public ImportOrdersController(
        IImportOrderService importOrderService,
        IImporterService importerService,
        ISupplierService supplierService,
        ICurrencyService currencyService,
        ICountryService countryService,
        ILandedCostService landedCostService)
    {
        _importOrderService = importOrderService;
        _importerService = importerService;
        _supplierService = supplierService;
        _currencyService = currencyService;
        _countryService = countryService;
        _landedCostService = landedCostService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _importOrderService.GetAllAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<ImportOrderViewModel>());
        }

        var model = result.Value!.Select(o => new ImportOrderViewModel
        {
            Id = o.Id,
            OrderNumber = o.OrderNumber,
            ImporterName = o.ImporterName,
            SupplierName = o.SupplierName,
            OriginCountryName = o.OriginCountryName,
            CurrencyCode = o.CurrencyCode,
            OrderDate = o.OrderDate,
            TransportMode = o.TransportMode,
            Status = o.Status,
            TotalFOB = o.TotalFOB,
            EstimatedTotal = o.EstimatedTotal,
            EstimatedTotalCurrencyCode = o.CalculationResult?.LocalCurrencyCode,
            HasCalculationResult = o.HasCalculationResult
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateImportOrderViewModel
        {
            OrderNumber = string.Empty,
            AvailableImporters = await _importerService.ToSelectListAsync(),
            AvailableSuppliers = await _supplierService.ToSelectListAsync(),
            AvailableCountries = await _countryService.ToSelectListAsync(),
            AvailableCurrencies = await _currencyService.ToSelectListAsync(),
            AvailableTransportModes = Enum.GetValues<TransportMode>(),
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateImportOrderViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableImporters = await _importerService.ToSelectListAsync();
            model.AvailableSuppliers = await _supplierService.ToSelectListAsync();
            model.AvailableCountries = await _countryService.ToSelectListAsync();
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync();
            model.AvailableTransportModes = Enum.GetValues<TransportMode>();
            return View(model);
        }

        var dto = new ImportOrderDto
        {
            OrderNumber = model.OrderNumber,
            ImporterId = model.ImporterId,
            SupplierId = model.SupplierId,
            OriginCountryId = model.OriginCountryId,
            CurrencyId = model.CurrencyId,
            OrderDate = model.OrderDate,
            TransportMode = model.TransportMode!.Value,
        };

        var result = await _importOrderService.CreateAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableImporters = await _importerService.ToSelectListAsync();
            model.AvailableSuppliers = await _supplierService.ToSelectListAsync();
            model.AvailableCountries = await _countryService.ToSelectListAsync();
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync();
            model.AvailableTransportModes = Enum.GetValues<TransportMode>();
            return View(model);
        }

        TempData["SuccessMessage"] = "Orden de importación registrada exitosamente.";
        return RedirectToAction(nameof(Details), new { id = result.Value });
    }

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var result = await _importOrderService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new ImportOrderDetailViewModel
        {
            Id = dto.Id,
            OrderNumber = dto.OrderNumber,
            ImporterName = dto.ImporterName,
            SupplierName = dto.SupplierName,
            OriginCountryName = dto.OriginCountryName,
            CurrencyCode = dto.CurrencyCode,
            OrderDate = dto.OrderDate,
            TransportMode = dto.TransportMode,
            Status = dto.Status,
            TotalFOB = dto.OrderProducts.Sum(op => op.TotalFob),
            TotalWeight = dto.OrderProducts.Sum(op => op.TotalWeight),
            TotalQuantity = dto.OrderProducts.Sum(op => op.Quantity),
            TotalVolume = dto.OrderProducts.Sum(op => op.TotalVolume.GetValueOrDefault()),
            EstimatedTotal = dto.EstimatedTotal,
            ImportExpenses = dto.ImportExpenses.ToList(),
            CalculationResult = dto.CalculationResult,
            OrderProducts = dto.OrderProducts.Select(op => new OrderProductViewModel
            {
                Id = op.Id,
                ProductName = op.ProductName,
                Quantity = op.Quantity,
                UnitPriceFOB = op.UnitPriceFOB,
                DesiredProfitMargin = op.DesiredProfitMargin,
                TotalFob = op.TotalFob,
                TotalWeight = op.TotalWeight,
                TotalVolume = op.TotalVolume
            }).ToList()
        };

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _importOrderService.GetOrderForEditingAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "La orden no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        var dto = result.Value!;
        var model = new EditImportOrderViewModel
        {
            Id = dto.Id,
            OrderNumber = dto.OrderNumber,
            ImporterId = dto.ImporterId,
            SupplierId = dto.SupplierId,
            OriginCountryId = dto.OriginCountryId,
            CurrencyId = dto.CurrencyId,
            OrderDate = dto.OrderDate,
            TransportMode = dto.TransportMode,
            HasCalculationResult = dto.HasCalculationResult
        };

        model.AvailableImporters = await _importerService.ToSelectListAsync(model.ImporterId);
        model.AvailableSuppliers = await _supplierService.ToSelectListAsync(model.SupplierId);
        model.AvailableCountries = await _countryService.ToSelectListAsync(model.OriginCountryId);
        model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.CurrencyId);
        model.AvailableTransportModes = Enum.GetValues<TransportMode>();
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditImportOrderViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            model.AvailableImporters = await _importerService.ToSelectListAsync(model.ImporterId);
            model.AvailableSuppliers = await _supplierService.ToSelectListAsync(model.SupplierId);
            model.AvailableCountries = await _countryService.ToSelectListAsync(model.OriginCountryId);
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.CurrencyId);
            model.AvailableTransportModes = Enum.GetValues<TransportMode>();
            return View(model);
        }

        var dto = new ImportOrderDto
        {
            Id = model.Id,
            OrderNumber = model.OrderNumber,
            ImporterId = model.ImporterId,
            SupplierId = model.SupplierId,
            OriginCountryId = model.OriginCountryId,
            CurrencyId = model.CurrencyId,
            OrderDate = model.OrderDate,
            TransportMode = model.TransportMode!.Value,
        };

        var result = await _importOrderService.UpdateAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableImporters = await _importerService.ToSelectListAsync(model.ImporterId);
            model.AvailableSuppliers = await _supplierService.ToSelectListAsync(model.SupplierId);
            model.AvailableCountries = await _countryService.ToSelectListAsync(model.OriginCountryId);
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.CurrencyId);
            model.AvailableTransportModes = Enum.GetValues<TransportMode>();
            return View(model);
        }

        TempData["SuccessMessage"] = "Orden actualizada exitosamente.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _importOrderService.GetOrderForDeletionAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "La orden no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var dto = result.Value!;
        var model = new DeleteImportOrderViewModel
        {
            Id = dto.Id,
            OrderNumber = dto.OrderNumber
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, DeleteImportOrderViewModel model)
    {
        var result = await _importOrderService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Orden eliminada del sistema.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Cancel(int id)
    {
        var result = await _importOrderService.GetOrderForCancellationAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "La orden no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }
        return View(result.Value);
    }

    [HttpPost, ActionName("Cancel")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CancelConfirmed(int id)
    {
        var result = await _importOrderService.CancelAsync(id);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess ? "Orden cancelada exitosamente." : result.ErrorMessage;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Calculate(int id)
    {
        var result = await _landedCostService.CalculateAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        TempData["SuccessMessage"] = "Cálculo oficial de landed cost generado exitosamente.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> ConfirmarCierre(int id)
    {
        var result = await _importOrderService.GetOrderForClosureAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "La orden no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Details), new { id });
        }

        return View("ConfirmClosure", result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ConfirmarCierrePost(int id)
    {
        var result = await _importOrderService.CloseAsync(id);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess ? "Orden cerrada exitosamente." : result.ErrorMessage;
        return RedirectToAction(nameof(Details), new { id });
    }
}
