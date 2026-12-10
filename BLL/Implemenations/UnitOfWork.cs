using Library.BLL.Interfaces;
using Library.DAL.Data;

namespace Library.BLL.Implemenations;

public class UnitOfWork : IUnitOfWork
{
    private readonly ApplicationDbContext _context;

    public IBookRepository Books { get; }

    public UnitOfWork(
        ApplicationDbContext context,
        IBookRepository books)
    {
        _context = context;
        Books = books;
    }

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}