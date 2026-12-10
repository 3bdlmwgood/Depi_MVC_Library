using Library.BLL.Interfaces;
using Library.DAL.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.PL.Controllers;

public class BooksController : Controller
{
    private readonly IUnitOfWork _unitOfWork;

    public BooksController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _unitOfWork.Books.GetAllAsync();

        return View(books);
    }

    public async Task<IActionResult> Details(int id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Book book)
    {
        if (!ModelState.IsValid)
            return View(book);

        var existingBook =
            await _unitOfWork.Books.GetBookByISBNAsync(book.ISBN);

        if (existingBook != null)
        {
            ModelState.AddModelError(
                nameof(book.ISBN),
                "This ISBN already exists.");

            return View(book);
        }

        book.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Books.AddAsync(book);

        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = "Book created successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Book book)
    {
        if (id != book.Id)
            return BadRequest();

        if (!ModelState.IsValid)
            return View(book);

        var existingBook =
            await _unitOfWork.Books.GetByIdAsync(id);

        if (existingBook == null)
            return NotFound();

        var duplicateISBN =
            await _unitOfWork.Books.GetBookByISBNAsync(book.ISBN);

        if (duplicateISBN != null && duplicateISBN.Id != id)
        {
            ModelState.AddModelError(
                nameof(book.ISBN),
                "This ISBN already exists.");

            return View(book);
        }

        existingBook.Title = book.Title;
        existingBook.Author = book.Author;
        existingBook.ISBN = book.ISBN;
        existingBook.Price = book.Price;
        existingBook.Quantity = book.Quantity;
        existingBook.Publisher = book.Publisher;

        _unitOfWork.Books.Update(existingBook);

        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = "Book updated successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        return View(book);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);

        if (book == null)
            return NotFound();

        _unitOfWork.Books.Delete(book);

        await _unitOfWork.SaveChangesAsync();

        TempData["Success"] = "Book deleted successfully.";

        return RedirectToAction(nameof(Index));
    }
}