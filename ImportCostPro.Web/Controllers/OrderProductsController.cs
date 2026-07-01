using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.OrderProducts;
using ImportCostPro.Application.Extensions;
using ImportCostPro.Application.ViewModels.Products;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Web.Controllers;

public class OrderProductsController : Controller
{
    private readonly IOrderProductService _orderProductService;
    private readonly IProductService _productService;
    private readonly IImportOrderService _importOrderService;

    public OrderProductsController(
        IOrderProductService orderProductService,
        IProductService productService,
        IImportOrderService importOrderService)
    {
        _orderProductService = orderProductService;
        _productService = productService;
        _importOrderService = importOrderService;
    }

    [HttpGet]
    public async Task<IActionResult> Create(int orderId)
    {
        var orderResult = await _importOrderService.GetOrderForProductRegistrationAsync(orderId);
        if (!orderResult.IsSuccess)
        {
            if (orderResult.ErrorMessage == "La orden no existe.") return NotFound();
            TempData["ErrorMessage"] = orderResult.ErrorMessage;
            return RedirectToAction("Details", "ImportOrders", new { id = orderId });
        }

        var model = new CreateOrderProductViewModel
        {
            OrderId = orderId,
            AvailableProducts = await _productService.ToSelectListAsync(),
            Quantity = 0,
            UnitPriceFOB = 0,
            DesiredProfitMargin = 0,
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateOrderProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableProducts = await _productService.ToSelectListAsync();
            return View(model);
        }

        var dto = new OrderProductDto
        {
            ImportOrderId = model.OrderId,
            ProductId = model.ProductId,
            Quantity = model.Quantity,
            UnitPriceFOB = model.UnitPriceFOB,
            DesiredProfitMargin = model.DesiredProfitMargin
        };

        var result = await _orderProductService.AddAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableProducts = await _productService.ToSelectListAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Producto agregado a la orden exitosamente.";
        return RedirectToAction("Details", "ImportOrders", new {id = model.OrderId});
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _orderProductService.GetOrderProductForEditingAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "El detalle de orden no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction("Index", "ImportOrders");
        }

        var dto = result.Value!;
        var model = new EditOrderProductViewModel
        {
            Id = dto.Id,
            OrderId = dto.ImportOrderId,
            ProductId = dto.ProductId,
            ProductName = dto.ProductName ?? string.Empty,
            Quantity = dto.Quantity,
            UnitPriceFOB = dto.UnitPriceFOB,
            DesiredProfitMargin = dto.DesiredProfitMargin
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditOrderProductViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var dto = new OrderProductDto
        {
            Id = model.Id,
            ImportOrderId = model.OrderId,
            ProductId = model.ProductId,
            Quantity = model.Quantity,
            UnitPriceFOB = model.UnitPriceFOB,
            DesiredProfitMargin = model.DesiredProfitMargin
        };

        var result = await _orderProductService.UpdateAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            return View(model);
        }

        TempData["SuccessMessage"] = "Línea de la orden actualizada exitosamente.";
        return RedirectToAction("Details", "ImportOrders", new {id = model.OrderId});
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _orderProductService.GetOrderProductForDeletionAsync(id);
        if (!result.IsSuccess)
        {
            if (result.ErrorMessage == "El detalle de orden no existe.") return NotFound();
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction("Index", "ImportOrders");
        }

        var dto = result.Value!;
        var model = new DeleteProductViewModel
        {
            Id = dto.Id,
            ProductName = dto.ProductName,
            OrderNumber =  dto.OrderNumber,
            OrderId = dto.ImportOrderId,
            Quantity = dto.Quantity,
            TotalFob = dto.TotalFob,
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, DeleteProductViewModel model)
    {
        var result = await _orderProductService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction("Details", "ImportOrders",  new { id = model.OrderId });
        }

        TempData["SuccessMessage"] = "Línea removida de la orden exitosamente.";
        return RedirectToAction("Details", "ImportOrders",  new { id = model.OrderId });
    }
}
