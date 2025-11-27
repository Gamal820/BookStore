using BookStore.APIV9.DataAccess;
using BookStore.Models;
using BookStore.Utitlies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaTicketSystem.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class PromotionController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PromotionController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/Admin/Promotion
        [HttpGet]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var promotions = await _context.Promotions
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return Ok(promotions);
        }

        // GET: api/Admin/Promotion/5
        [HttpGet("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var promo = await _context.Promotions
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

            if (promo == null)
                return NotFound();

            return Ok(promo);
        }

        // POST: api/Admin/Promotion
        [HttpPost]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(Promotion promotion, CancellationToken cancellationToken)
        {
            await _context.Promotions.AddAsync(promotion, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return CreatedAtAction(nameof(GetOne), new { id = promotion.Id }, new
            {
                success = "Promotion Created Successfully"
            });
        }

        // PUT: api/Admin/Promotion/5
        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, Promotion promotion, CancellationToken cancellationToken)
        {
            var promoInDb = await _context.Promotions.FindAsync(id, cancellationToken);

            if (promoInDb == null)
                return NotFound();

            promoInDb.Code = promotion.Code;
           promoInDb.Discount = promotion.Discount;
            promoInDb.PublishAt = promotion.PublishAt;
            promoInDb.ValidTo = promotion.ValidTo;

            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }

        // DELETE: api/Admin/Promotion/5
        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var promo = await _context.Promotions.FindAsync(id, cancellationToken);

            if (promo == null)
                return NotFound();

            _context.Promotions.Remove(promo);
            await _context.SaveChangesAsync(cancellationToken);

            return NoContent();
        }
    }
}
