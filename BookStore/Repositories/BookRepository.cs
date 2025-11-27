using BookStore.Models;
using BookStore.Repositories.IRepositories;
using BookStore.APIV9.DataAccess;

namespace BookStore.Repositories
{
    public class BookRepository : Repository<Book>, IBookRepository
    {
        private ApplicationDbContext _context; 

        public BookRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task AddRangeAsync(IEnumerable<Book> Books, CancellationToken cancellationToken = default)
        {
            await _context.AddRangeAsync(Books, cancellationToken);
        }
    }

}

