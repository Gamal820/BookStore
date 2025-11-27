using BookStore.DTOs.Request;
using BookStore.Models;
using BookStore.Repositories.IRepositories;
using BookStore.Utitlies;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BookStore.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AuthorsController : ControllerBase
    {
        private readonly IRepository<Author> _authorRepository;

        public AuthorsController(IRepository<Author> authorRepository)
        {
            _authorRepository = authorRepository;
        }

        [HttpGet("")]
        public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
        {
            var authors = await _authorRepository.GetAsync(tracked: false, cancellationToken: cancellationToken);

            // Add Filter

            return Ok(authors.Select(e => new
            {
                e.Id,
                e.Name,
                e.Description,
                e.Status,
            }).AsEnumerable());
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken, tracked: false);

            if (author is null)
                return NotFound();

            //return View(new UpdateauthorRequest()
            //{
            //    Id = author.Id,
            //    Name = author.Name,
            //    Description = author.Description,
            //    Status = author.Status,
            //    Img = author.Img,
            //});

            return Ok(author);
        }

        [HttpPost("")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(CreateAuthorRequest createAuthorRequest, CancellationToken cancellationToken)
        {
            Author author = createAuthorRequest.Adapt<Author>();

            if (createAuthorRequest.Img is not null && createAuthorRequest.Img.Length > 0)
            {
                // Save Img in wwwroot
                var fileName = Guid.NewGuid().ToString() + Path.GetExtension(createAuthorRequest.Img.FileName);
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\author_images", fileName);

                using (var stream = System.IO.File.Create(filePath))
                {
                    await createAuthorRequest.Img.CopyToAsync(stream);
                }

                // Save Img in db
                author.Img = fileName;
            }

            // Save author in db
            await _authorRepository.AddAsync(author, cancellationToken);
            await _authorRepository.CommitAsync(cancellationToken);

            return CreatedAtAction(nameof(GetOne), new { id = author.Id }, new
            {
                success_notifaction = "Add Author Successfully"
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, UpdateAuthorRequest updateAuthorRequest, CancellationToken cancellationToken)
        {
            var authorInDb = await _authorRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (authorInDb is null)
                return NotFound();

            if (updateAuthorRequest.NewImg is not null)
            {
                if (updateAuthorRequest.NewImg.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(updateAuthorRequest.NewImg.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Author_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await updateAuthorRequest.NewImg.CopyToAsync(stream);
                    }

                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Author_images", authorInDb.Img);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);

                    // Save Img in db
                    authorInDb.Img = fileName;
                }
            }

            authorInDb.Name = updateAuthorRequest.Name;
            authorInDb.Description = updateAuthorRequest.Description;
            authorInDb.Status = updateAuthorRequest.Status;

            await _authorRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var author = await _authorRepository.GetOneAsync(e => e.Id == id);

            if (author is null)
                return NotFound();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Author_images", author.Img);
            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);

            _authorRepository.Delete(author);
            await _authorRepository.CommitAsync(cancellationToken);

            return NoContent();
        }
    }
}