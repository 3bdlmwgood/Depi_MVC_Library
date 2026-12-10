namespace Library.BLL.Interfaces;

public interface IUnitOfWork
{
    IBookRepository Books { get; }

    Task<int> SaveChangesAsync();
}