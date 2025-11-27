using BookStore.APIV9.DataAccess;
using BookStore.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Areas.Customer.Controllers { 
    [Route("api/cart")]
    [ApiController]
    [Authorize]
    public class CartsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CartsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

 
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var user = await _userManager.GetUserAsync(User);

            var items = await _context.Carts
                .Include(c => c.Book)
                .Where(c => c.ApplicationUserId == user.Id)
                .ToListAsync();

            return Ok(new
            {
                total = items.Sum(i => i.Price * i.Count),
                items
            });
        }


        
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] int bookId)
        {
            var user = await _userManager.GetUserAsync(User);

            var book = await _context.Books.FindAsync(bookId);
            if (book == null) return NotFound("Book not found");

            var existing = await _context.Carts
                .FirstOrDefaultAsync(c => c.BookId == bookId && c.ApplicationUserId == user.Id);

            if (existing != null)
            {
                existing.Count++;
            }
            else
            {
                await _context.Carts.AddAsync(new Cart
                {
                    BookId = bookId,
                    ApplicationUserId = user.Id,
                    Price = book.Price,
                    Count = 1
                });
            }

            await _context.SaveChangesAsync();
            return Ok(new { message = $"{book.Name} added to cart" });
        }


        
        [HttpPut("increment/{id}")]
        public async Task<IActionResult> Increment(int id)
        {
            var item = await _context.Carts.FindAsync(id);
            if (item == null) return NotFound();

            item.Count++;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Item incremented" });
        }


       
        [HttpPut("decrement/{id}")]
        public async Task<IActionResult> Decrement(int id)
        {
            var item = await _context.Carts.FindAsync(id);
            if (item == null) return NotFound();

            if (item.Count > 1)
                item.Count--;

            await _context.SaveChangesAsync();

            return Ok(new { message = "Item decremented" });
        }


        
        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> Remove(int id)
        {
            var item = await _context.Carts.FindAsync(id);
            if (item == null) return NotFound();

            _context.Carts.Remove(item);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Item removed" });
        }
    }
}
