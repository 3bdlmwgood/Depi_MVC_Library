using Library.DAL.Models;

namespace Library.BLL.Interfaces;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<Book?> GetBookByISBNAsync(string isbn);
    Task<IEnumerable<Book>> SearchAsync(string searchValue);
}