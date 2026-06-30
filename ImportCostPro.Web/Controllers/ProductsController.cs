using Microsoft.AspNetCore.Mvc;
using ImportCostPro.Application.Interfaces;
using ImportCostPro.Application.DTOs;
using ImportCostPro.Application.ViewModels.Products;
using ImportCostPro.Application.Extensions;
using ImportCostPro.Application.ViewModels.Countries;
using ImportCostPro.Application.ViewModels.TariffCategories;
using ImportCostPro.Persistence.Enums;

namespace ImportCostPro.Web.Controllers;

public class ProductsController : Controller
{
    private readonly IProductService _productService;
    private readonly ICountryService _countryService;
    private readonly ITariffCategoryService _tariffCategoryService;

    public ProductsController(
        IProductService productService,
        ICountryService countryService,
        ITariffCategoryService tariffCategoryService)
    {
        _productService = productService;
        _countryService = countryService;
        _tariffCategoryService = tariffCategoryService;
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _productService.GetAllAsync();
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return View(new List<ProductViewModel>());
        }

        var model = result.Value!.Select(p => new ProductViewModel
        {
            Id = p.Id,
            Name = p.Name,
            ReferenceCode = p.ReferenceCode,
            DefaultOriginCountryName = p.DefaultOriginCountryName,
            TariffCategoryCode = p.TariffCategoryCode,
            UnitWeight = p.UnitWeight,
            Length = p.Length,
            Width = p.Width,
            Height = p.Height,
            UnitOfMeasure = p.UnitOfMeasure,
            IsActive = p.IsActive
        }).ToList();

        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateProductViewModel
        {
            Name = string.Empty,
            ReferenceCode = string.Empty,
            DefaultOriginCountryId = null,
            TariffCategoryId = null,
            UnitWeight = 0,
            Length = null,
            Width = null,
            Height = null,
            Description = null,
            IsActive = true,
            AvailableOriginCountries = await _countryService.ToSelectListAsync(),
            AvailableTariffCategories = await _tariffCategoryService.ToSelectListAsync(),
            AvailableUnitsOfMeasure = Enum.GetValues<UnitOfMeasure>()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateProductViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.AvailableOriginCountries = await _countryService.ToSelectListAsync();
            model.AvailableTariffCategories = await _tariffCategoryService.ToSelectListAsync();
            model.AvailableUnitsOfMeasure = Enum.GetValues<UnitOfMeasure>();
            return View(model);
        }

        var dto = new ProductDto
        {
            Name = model.Name,
            ReferenceCode = model.ReferenceCode,
            DefaultOriginCountryId = model.DefaultOriginCountryId!.Value,
            TariffCategoryId = model.TariffCategoryId!.Value,
            UnitWeight = model.UnitWeight,
            Length = model.Length,
            Width = model.Width,
            Height = model.Height,
            UnitOfMeasure = model.UnitOfMeasure,
            Description = model.Description,
            IsActive = model.IsActive
        };

        var result = await _productService.AddAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableOriginCountries = await _countryService.ToSelectListAsync();
            model.AvailableTariffCategories = await _tariffCategoryService.ToSelectListAsync();
            return View(model);
        }

        TempData["SuccessMessage"] = "Producto catalogado de forma exitosa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _productService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new EditProductViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            ReferenceCode = dto.ReferenceCode,
            DefaultOriginCountryId = dto.DefaultOriginCountryId,
            TariffCategoryId = dto.TariffCategoryId,
            UnitWeight = dto.UnitWeight,
            Length = dto.Length,
            Width = dto.Width,
            Height = dto.Height,
            UnitOfMeasure = dto.UnitOfMeasure,
            Description = dto.Description,
            IsActive = dto.IsActive,
            AvailableOriginCountries = await _countryService.ToSelectListAsync(dto.DefaultOriginCountryId),
            AvailableTariffCategories = await _tariffCategoryService.ToSelectListAsync(dto.TariffCategoryId),
            AvailableUnitsOfMeasure = Enum.GetValues<UnitOfMeasure>()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditProductViewModel model)
    {
        if (id != model.Id) return BadRequest();
        if (!ModelState.IsValid)
        {
            model.AvailableOriginCountries = await _countryService.ToSelectListAsync(model.DefaultOriginCountryId);
            model.AvailableTariffCategories = await _tariffCategoryService.ToSelectListAsync(model.TariffCategoryId);
            model.AvailableUnitsOfMeasure = Enum.GetValues<UnitOfMeasure>();
            return View(model);
        }

        var dto = new ProductDto
        {
            Id = model.Id,
            Name = model.Name,
            ReferenceCode = model.ReferenceCode,
            DefaultOriginCountryId = model.DefaultOriginCountryId!.Value,
            TariffCategoryId = model.TariffCategoryId!.Value,
            UnitWeight = model.UnitWeight,
            Length = model.Length,
            Width = model.Width,
            Height = model.Height,
            UnitOfMeasure = model.UnitOfMeasure,
            Description = model.Description,
            IsActive = model.IsActive
        };

        var result = await _productService.UpdateAsync(dto);
        if (!result.IsSuccess)
        {
            ModelState.AddModelError(string.Empty, result.ErrorMessage);
            model.AvailableOriginCountries = await _countryService.ToSelectListAsync(model.DefaultOriginCountryId);
            model.AvailableTariffCategories = await _tariffCategoryService.ToSelectListAsync(model.TariffCategoryId);
            model.AvailableUnitsOfMeasure = Enum.GetValues<UnitOfMeasure>();

            return View(model);
        }

        TempData["SuccessMessage"] = "Producto actualizado de forma exitosa.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _productService.GetByIdAsync(id);
        if (!result.IsSuccess) return NotFound();

        var dto = result.Value!;
        var model = new ProductViewModel
        {
            Id = dto.Id,
            Name = dto.Name,
            ReferenceCode = dto.ReferenceCode,
            DefaultOriginCountryName = dto.DefaultOriginCountryName,
            TariffCategoryCode = dto.TariffCategoryCode,
            UnitWeight = dto.UnitWeight,
            Length = dto.Length,
            Width = dto.Width,
            Height = dto.Height,
            UnitOfMeasure = dto.UnitOfMeasure,
            IsActive = dto.IsActive
        };

        return View(model);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _productService.DeleteAsync(id);
        if (!result.IsSuccess)
        {
            TempData["ErrorMessage"] = result.ErrorMessage;
            return RedirectToAction(nameof(Index));
        }

        TempData["SuccessMessage"] = "Producto eliminado correctamente de los almacenes base.";
        return RedirectToAction(nameof(Index));
    }
}