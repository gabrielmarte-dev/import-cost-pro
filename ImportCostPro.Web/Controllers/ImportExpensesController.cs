using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.ViewModels.Currencies;
using ImportCostPro.Application.ViewModels.ImportExpenses;
using ImportCostPro.Persistence.Enums;
using ImportCostPro.Application.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace ImportCostPro.Web.Controllers;

public class ImportExpensesController : Controller
{
    private readonly IImportExpenseService _expenseService;
    private readonly ICurrencyService _currencyService;
    private readonly IImportOrderService _importOrderService;

    public ImportExpensesController(
        IImportExpenseService expenseService,
        ICurrencyService currencyService,
        IImportOrderService importOrderService)
    {
        _expenseService = expenseService;
        _currencyService = currencyService;
        _importOrderService = importOrderService;
    }

    [HttpGet]
    public async Task<IActionResult> Index(int? SelectedOrderId)
    {
        var ordersResult = await _importOrderService.GetOpenOrdersAsync();
        var openOrders = ordersResult.IsSuccess
            ? ordersResult.Value!.ToList()
            : [];

        var model = new ImportExpenseIndexViewModel
        {
            SelectedOrderId = SelectedOrderId,
            AvailableOrders = openOrders
        };

        if (SelectedOrderId.HasValue)
        {
            if (openOrders.All(o => o.Id != SelectedOrderId.Value))
            {
                TempData["ErrorMessage"] = "Solo se pueden gestionar gastos de órdenes abiertas.";
                model.SelectedOrderId = null;
            }
            else
            {
                var expensesResult = await _expenseService.GetByOrderIdAsync(SelectedOrderId.Value);
                if (!expensesResult.IsSuccess)
                    TempData["ErrorMessage"] = expensesResult.ErrorMessage;
                else
                    model.Expenses = expensesResult.Value!.ToList();
            }
        }

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create(int orderId)
    {
        var orderResult = await _importOrderService.GetOrderForExpenseRegistrationAsync(orderId);
        if (!orderResult.IsSuccess)
        {
            if (orderResult.ErrorMessage == "La orden no existe.") return NotFound();
            TempData["ErrorMessage"] = orderResult.ErrorMessage;
            return RedirectToAction("Details", "ImportOrders", new { id = orderId });
        }

        return View(new RegisterExpenseViewModel
        {
            ImportOrderId = orderId,
            OrderNumber = orderResult.Value!.OrderNumber,
            AvailableCurrencies = await _currencyService.ToSelectListAsync(useDetailedFormat: true),
            ExpenseDate = DateOnly.FromDateTime(DateTime.Today)
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(RegisterExpenseViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(useDetailedFormat: true);
            return View(model);
        }

        var dto = Map(model);
        var result = await _expenseService.AddAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(useDetailedFormat: true);
            return View(model);
        }

        TempData["SuccessMessage"] = "Gasto de importación registrado exitosamente.";
        return RedirectToAction("Details", "ImportOrders", new { id = model.ImportOrderId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _expenseService.GetExpenseForEditingAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "El gasto de importación no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction("Index", "ImportOrders");
        }

        var dto = result.Value!;
        return View(new EditExpenseViewModel
        {
            Id = dto.Id,
            ImportOrderId = dto.ImportOrderId,
            OrderNumber = dto.OrderNumber,
            ExpenseType = dto.ExpenseType,
            Amount = dto.Amount,
            CurrencyId = dto.CurrencyId,
            AvailableCurrencies = await _currencyService.ToSelectListAsync(dto.CurrencyId, useDetailedFormat: true),
            DistributionMethod = dto.DistributionMethod,
            ExpenseDate = dto.ExpenseDate
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditExpenseViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.CurrencyId, useDetailedFormat: true);
            return View(model);
        }

        var dto = Map(model);
        dto.Id = model.Id;
        var result = await _expenseService.UpdateAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableCurrencies = await _currencyService.ToSelectListAsync(model.CurrencyId, useDetailedFormat: true);
            return View(model);
        }

        TempData["SuccessMessage"] = "Gasto de importación actualizado exitosamente.";
        return RedirectToAction("Details", "ImportOrders", new { id = model.ImportOrderId });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _expenseService.GetExpenseForDeletionAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "El gasto de importación no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction("Index", "ImportOrders");
        }

        return View(result.Value);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, int importOrderId)
    {
        var result = await _expenseService.DeleteAsync(id);
        TempData[result.IsSuccess ? "SuccessMessage" : "ErrorMessage"] =
            result.IsSuccess ? "Gasto de importación eliminado exitosamente." : result.ErrorMessage;
        return RedirectToAction("Details", "ImportOrders", new { id = importOrderId });
    }

    private static ImportExpenseDto Map(RegisterExpenseViewModel model) => new()
    {
        ImportOrderId = model.ImportOrderId,
        ExpenseType = model.ExpenseType!.Value,
        Amount = model.Amount,
        CurrencyId = model.CurrencyId,
        DistributionMethod = model.DistributionMethod!.Value,
        ExpenseDate = model.ExpenseDate
    };
}
