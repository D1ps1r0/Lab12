using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ProductCatalogMVC.Data;
using ProductCatalogMVC.Models;
namespace ProductCatalogMVC.Controllers;
public sealed class ProductsController : Controller
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;
    [AllowAnonymous]
    public async Task<IActionResult> Index(string? search, int? category, string? sort)
    {
        IQueryable<Product> query = _db.Products.AsNoTracking().Include(x => x.Category);
        if (!string.IsNullOrWhiteSpace(search)) query = query.Where(x => x.Name.Contains(search));
        if (category.HasValue) query = query.Where(x => x.CategoryId == category.Value);
        query = sort switch
        {
            "price" => query.OrderBy(x => x.Price),
            "price_desc" => query.OrderByDescending(x => x.Price),
            "name_desc" => query.OrderByDescending(x => x.Name),
            _ => query.OrderBy(x => x.Name)
        };
        ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(x => x.Name).ToListAsync(), "Id", "Name", category);
        ViewBag.Search = search;
        ViewBag.Sort = sort;
        return View(await query.ToListAsync());
    }
    [AllowAnonymous]
    public async Task<IActionResult> Details(int id)
    {
        var product = await _db.Products.Include(x => x.Category).AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return product is null ? NotFound() : View(product);
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create()
    {
        await FillCategories();
        return View(new ProductInputModel());
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(ProductInputModel input)
    {
        await CheckCategory(input.CategoryId);
        if (!ModelState.IsValid) { await FillCategories(); return View(input); }
        Product product = new() { Name = input.Name.Trim(), Description = input.Description?.Trim() ?? "", Price = input.Price, CategoryId = input.CategoryId };
        _db.Products.Add(product);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id = product.Id });
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await FillCategories();
        return View(new ProductInputModel { Name = product.Name, Description = product.Description, Price = product.Price, CategoryId = product.CategoryId });
    }
    [HttpPost, ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> Edit(int id, ProductInputModel input)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        await CheckCategory(input.CategoryId);
        if (!ModelState.IsValid) { await FillCategories(); return View(input); }
        product.Name = input.Name.Trim(); product.Description = input.Description?.Trim() ?? "";
        product.Price = input.Price; product.CategoryId = input.CategoryId;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Details), new { id });
    }
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await _db.Products.Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        return product is null ? NotFound() : View(product);
    }
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken, Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null) return NotFound();
        _db.Products.Remove(product);
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }
    [AllowAnonymous]
    public IActionResult Error() => View();
    private async Task FillCategories() => ViewBag.Categories = new SelectList(await _db.Categories.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    private async Task CheckCategory(int id)
    {
        if (!await _db.Categories.AnyAsync(x => x.Id == id)) ModelState.AddModelError(nameof(ProductInputModel.CategoryId), "Вибрана категорія не існує.");
    }
}
