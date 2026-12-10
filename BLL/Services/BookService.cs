using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Models;

namespace Library.BLL.Services;

public class BookService : IBookService
{
    private readonly IUnitOfWork _unitOfWork;

    public BookService(IUnitOfWork unitOfWork)
        => _unitOfWork = unitOfWork;

    public async Task<Result<PaginatedList<Book>>> GetAllAsync(string? searchValue, int pageIndex, int pageSize)
    {
        var books = string.IsNullOrWhiteSpace(searchValue)
            ? await _unitOfWork.Books.GetAllAsync()
            : await _unitOfWork.Books.SearchAsync(searchValue);

        var paginatedList = PaginatedList<Book>.Create(books, pageIndex, pageSize);

        return Result<PaginatedList<Book>>.Success(paginatedList);
    }

    public async Task<Result<Book>> GetByIdAsync(int id)
    {
        var book = await _unitOfWork.Books.GetByIdAsync(id);

        return book is null
            ? Result<Book>.Failure("Book is not found.")
            : Result<Book>.Success(book);
    }

    public async Task<Result<Book>> CreateAsync(Book book)
    {
        var existing = await _unitOfWork.Books.GetBookByISBNAsync(book.ISBN);
        if (existing is not null)
            return Result<Book>.Failure("This ISBN already exists.");

        book.CreatedAt = DateTime.UtcNow;

        await _unitOfWork.Books.AddAsync(book);
        await _unitOfWork.SaveChangesAsync();

        return Result<Book>.Success(book);
    }

    public async Task<Result<Book>> UpdateAsync(Book book)
    {
        var result = await GetByIdAsync(book.Id);
        if (!result.Succeeded || result.Data is null)
            return result;

        var duplicate = await _unitOfWork.Books.GetBookByISBNAsync(book.ISBN);
        if (duplicate is not null && duplicate.Id != book.Id)
            return Result<Book>.Failure("This ISBN already exists.");

        var existing = result.Data;
        existing.Title = book.Title;
        existing.Author = book.Author;
        existing.ISBN = book.ISBN;
        existing.Price = book.Price;
        existing.Quantity = book.Quantity;
        existing.Publisher = book.Publisher;

        _unitOfWork.Books.Update(existing);
        await _unitOfWork.SaveChangesAsync();

        return Result<Book>.Success(existing);
    }

    public async Task<Result<Book>> DeleteAsync(int id)
    {
        var result = await GetByIdAsync(id);
        if (!result.Succeeded || result.Data is null)
            return result;

        _unitOfWork.Books.Delete(result.Data);
        await _unitOfWork.SaveChangesAsync();

        return result;
    }
}
