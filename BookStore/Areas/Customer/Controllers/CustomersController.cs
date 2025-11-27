using BookStore.APIV9.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Areas.Customer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private const int PageSize = 4;

        public BooksController(ApplicationDbContext context)
        {
            _context = context;
        }

        
        [HttpGet("all")]
        public async Task<IActionResult> GetBooks(
            string? name,
            int? categoryId,
            int? publisherId,
            decimal? minPrice,
            decimal? maxPrice,
            int page = 1)
        {
            var query = _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .AsQueryable();

            //   Filters
            if (!string.IsNullOrEmpty(name))
                query = query.Where(b => b.Name.Contains(name));

            if (categoryId != null)
                query = query.Where(b => b.CategoryId == categoryId);

            if (publisherId != null)
                query = query.Where(b => b.AuthorId == publisherId);

            if (minPrice != null)
                query = query.Where(b => b.Price >= minPrice);

            if (maxPrice != null)
                query = query.Where(b => b.Price <= maxPrice);

            //   Pagination
            var totalBooks = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalBooks / (double)PageSize);

            var books = await query
                .OrderBy(b => b.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            return Ok(new
            {
                page,
                totalPages,
                totalBooks,
                data = books
            });
        }

      

        [HttpGet("category/{id}")]
        public async Task<IActionResult> GetBooksByCategory(int id, int page = 1)
        {
            var query = _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Where(b => b.CategoryId == id);

            var totalBooks = await query.CountAsync();
            var totalPages = (int)Math.Ceiling(totalBooks / (double)PageSize);

            var books = await query
                .OrderBy(b => b.Id)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            var category = await _context.Categories.FindAsync(id);

            return Ok(new
            {
                category = category?.Name ?? "Unknown",
                page,
                totalPages,
                data = books
            });
        }

         
        [HttpGet("{id}")]
        public async Task<IActionResult> GetBookDetails(int id)
        {
            var book = await _context.Books
                .Include(b => b.Category)
                .Include(b => b.Author)
                .Include(b => b.BookSubImages)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
                return NotFound(new { message = "Book not found" });

            return Ok(book);
        }
    }
}
