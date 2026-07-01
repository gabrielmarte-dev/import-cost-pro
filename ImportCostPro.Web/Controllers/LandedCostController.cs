using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.ViewModels.LandedCost;
using ImportCostPro.Persistence.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Linq;

namespace ImportCostPro.Web.Controllers;

public class LandedCostController : Controller
{
    private readonly IImportOrderService _importOrderService;
    private readonly ILandedCostService _landedCostService;

    public LandedCostController(IImportOrderService importOrderService, ILandedCostService landedCostService)
    {
        _importOrderService = importOrderService;
        _landedCostService = landedCostService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _importOrderService.GetOpenOrdersAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<CalculateLandedCostOrderViewModel>());
        }

        var openOrders = result.Value!
            .Select(o => new CalculateLandedCostOrderViewModel
            {
                Id = o.Id,
                OrderNumber = o.OrderNumber
            })
            .ToList();

        return View(openOrders);
    }

    [HttpGet]
    public async Task<IActionResult> Calculate(int orderId)
    {
        var result = await _importOrderService.GetOrderForCalculationAsync(orderId);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        var order = result.Value!;
        return View(new CalculateLandedCostViewModel
        {
            ImportOrderId = order.Id,
            OrderNumber = order.OrderNumber,
            Status = order.Status.ToString(),
            TotalFOB = order.TotalFOB
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CalculateConfirmed(int orderId)
    {
        var result = await _landedCostService.CalculateAsync(orderId);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Calculate), new { orderId });
        }

        TempData["SuccessMessage"] = "Cálculo oficial de landed cost generado exitosamente.";
        return RedirectToAction("Details", "ImportOrders", new { id = orderId });
    }
}
