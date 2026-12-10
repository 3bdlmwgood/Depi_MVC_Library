using Library.BLL.Interfaces;
using Library.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.PL.Controllers;
using AutoMapper;

public class BooksController : Controller
{
    private const int PageSize = 10;
    private readonly IBookService _bookService;

    private readonly IMapper _mapper;

    public BooksController(IBookService bookService, IMapper mapper)
    {
        _bookService = bookService;
        _mapper = mapper;
    }

    public async Task<IActionResult> Index(string? searchValue, int pageIndex = 1)
    {
        var result = await _bookService.GetAllAsync(searchValue, pageIndex, PageSize);

        if (!result.Succeeded || result.Data is null)
            return Problem(result.Error);

        ViewData["SearchValue"] = searchValue;
        return View(result.Data);
    }

    [HttpGet]
    public Task<IActionResult> Details(int? id)
        => BookHandlerAsync(id, nameof(Details));

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        var result = await _bookService.CreateAsync(book);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(book);
        }

        TempData["Success"] = "Book created successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public Task<IActionResult> Edit(int? id)
        => BookHandlerAsync(id, nameof(Edit));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(book);

        var result = await _bookService.UpdateAsync(book);

        if (!result.Succeeded)
        {
            ModelState.AddModelError(string.Empty, result.Error!);
            return View(book);
        }

        TempData["Success"] = "Book updated successfully.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public Task<IActionResult> Delete(int? id)
        => BookHandlerAsync(id, nameof(Delete));

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _bookService.DeleteAsync(id);

        if (!result.Succeeded)
            return NotFound();

        TempData["Success"] = "Book deleted successfully.";
        return RedirectToAction(nameof(Index));
    }

    // Shared handler for Details / Edit / Delete (GET)
    private async Task<IActionResult> BookHandlerAsync(int? id, string viewName)
    {
        if (!id.HasValue)
            return BadRequest();

        var result = await _bookService.GetByIdAsync(id.Value);

        if (!result.Succeeded || result.Data is null)
            return NotFound();

        return View(viewName, result.Data);
    }
}