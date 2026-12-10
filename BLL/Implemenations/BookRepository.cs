using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Implemenations;

public class BookRepository
    : GenericRepository<Book>, IBookRepository
{
    public BookRepository(ApplicationDbContext context)
        : base(context)
    {
    }

    public async Task<Book?> GetBookByISBNAsync(string isbn)
    {
        return await _context.Books
            .FirstOrDefaultAsync(b =>
                b.ISBN == isbn && !b.IsDeleted);
    }

    public async Task<IEnumerable<Book>> SearchAsync(string searchValue)
    {
        var value = searchValue.Trim();

        return await _dbSet
            .AsNoTracking()
            .Where(b => !b.IsDeleted &&
                       (b.Title.Contains(value) || b.Author.Contains(value)))
            .ToListAsync();
    }
}