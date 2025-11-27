using BookStore.APIV9.DataAccess;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace  BookStore.Areas.Customer.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FavoriteController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FavoriteController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        
        [HttpGet]
        public async Task<IActionResult> GetFavorites()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var favorites = await _context.FavoriteBooks
                .Include(f => f.Book)
                .Where(f => f.ApplicationUserId == user.Id)
                .ToListAsync();

            return Ok(favorites);
        }


        
        [HttpPost("add")]
        public async Task<IActionResult> AddToFavorite([FromBody] int bookId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var book = await _context.Books.FindAsync(bookId);
            if (book == null)
                return NotFound(new { message = "Book not found" });

            var exist = await _context.FavoriteBooks
                .AnyAsync(f => f.BookId == bookId && f.ApplicationUserId == user.Id);

            if (exist)
                return BadRequest(new { message = "Book already in favorites" });

            var fav = new FavoriteBook
            {
                BookId = bookId,
                ApplicationUserId = user.Id
            };

            _context.FavoriteBooks.Add(fav);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Book added to favorites successfully" });
        }
         
        
        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var favorite = await _context.FavoriteBooks
                .FirstOrDefaultAsync(f => f.Id == id && f.ApplicationUserId == user.Id);

            if (favorite == null)
                return NotFound(new { message = "Favorite not found" });

            _context.FavoriteBooks.Remove(favorite);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Book removed from favorites" });
        }


        
        [HttpGet("isFavorite/{bookId}")]
        public async Task<IActionResult> IsFavorite(int bookId)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            bool exist = await _context.FavoriteBooks
                .AnyAsync(f => f.BookId == bookId && f.ApplicationUserId == user.Id);

            return Ok(new { isFavorite = exist });
        }
    }
}
