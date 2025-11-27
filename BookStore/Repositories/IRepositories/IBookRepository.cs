using BookStore.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;
using BookStore.Models;

namespace BookStore.Repositories.IRepositories
{
    public interface IBookRepository : IRepository<Book>
    {
        Task AddRangeAsync(IEnumerable<Book> Books, CancellationToken cancellationToken = default);
    }
}