using BookStore.APIV9.DataAccess;
using BookStore.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace  BookStore.Areas.Customer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CheckoutsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public CheckoutsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

       
        [HttpPost("success")]
        public async Task<IActionResult> Success()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
                return Unauthorized(new { message = "User not logged in" });

            // Remove user's cart items
            var cartItems = _context.Carts.Where(c => c.ApplicationUserId == user.Id);

            _context.Carts.RemoveRange(cartItems);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Payment completed successfully. Cart cleared." });
        }

       
        [HttpPost("cancel")]
        public IActionResult Cancel()
        {
            return Ok(new { message = "Payment cancelled by user." });
        }
    }
}
