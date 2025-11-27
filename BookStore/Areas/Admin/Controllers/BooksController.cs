using BookStore.APIV9.DataAccess;
using BookStore.DTOs.Request;
using BookStore.DTOs.Response;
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
    public class BooksController : ControllerBase
    {
        private readonly ApplicationDbContext _context;// = new();
        private readonly IBookRepository _BookRepository;
        private readonly IRepository<Category> _categoryRepository;// = new();
        private readonly IRepository<Author> _AuthorRepository;// = new();
        private readonly IRepository<BookSubImage> _BookSubImageRepository;// = new();
        private readonly ILogger<BooksController> _logger;

        public BooksController(ApplicationDbContext context, IBookRepository BookRepository, IRepository<Category> categoryRepository, IRepository<Author> AuthorRepository, IRepository<BookSubImage> BookSubImageRepository,
              ILogger<BooksController> logger)
        {
            _context = context;
            _BookRepository = BookRepository;
            _categoryRepository = categoryRepository;
            _AuthorRepository = AuthorRepository;
            _BookSubImageRepository = BookSubImageRepository;
           _logger = logger;
        }

        [HttpPost("Get")]
        public async Task<IActionResult> GetAll(FilterBookRequest filterBookRequest, CancellationToken cancellationToken, [FromQuery] int page = 1)
        {
            const decimal discount = 50;
            var Books = await _BookRepository.GetAsync(includes: [e => e.Category, e => e.Author], tracked: false, cancellationToken: cancellationToken);

            #region Filter Book
            FilterBookResponse filterBookResponse = new();

            // Add Filter 
            if (filterBookRequest.name is not null)
            {
                Books = Books.Where(e => e.Name.Contains(filterBookRequest.name.Trim()));
                filterBookResponse.Name = filterBookRequest.name;
            }

            if (filterBookRequest.minPrice is not null)
            {
                Books = Books.Where(e => e.Price - e.Price * e.Discount / 100 > filterBookRequest.minPrice);
                filterBookResponse.MinPrice = filterBookRequest.minPrice;
            }

            if (filterBookRequest.maxPrice is not null)
            {
                Books = Books.Where(e => e.Price - e.Price * e.Discount / 100 < filterBookRequest.maxPrice);
                filterBookResponse.MaxPrice = filterBookRequest.maxPrice;
            }

            if (filterBookRequest.categoryId is not null)
            {
                Books = Books.Where(e => e.CategoryId == filterBookRequest.categoryId);
                filterBookResponse.CategoryId = filterBookRequest.categoryId;
            }

            if (filterBookRequest.AuthorId is not null)
            {
                Books = Books.Where(e => e.AuthorId == filterBookRequest.AuthorId);
                filterBookResponse.AuthorId = filterBookRequest.AuthorId;
            }

            if (filterBookRequest.lessQuantity)
            {
                Books = Books.OrderBy(e => e.Quantity);
                filterBookResponse.LessQuantity = filterBookRequest.lessQuantity;
            }

            #endregion

            #region Pagination
            PaginationResponse paginationResponse = new();

            // Pagination
            paginationResponse.TotalPages = Math.Ceiling(Books.Count() / 8.0);
            paginationResponse.CurrentPage = page;
            Books = Books.Skip((page - 1) * 8).Take(8); // 0 .. 8 
            #endregion

            return Ok(new
            {
                Books = Books.AsEnumerable(),
                FilterBookResponse = filterBookResponse,
                PaginationResponse = paginationResponse
            });
        }

        [HttpGet("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {
            var Book = await _BookRepository.GetOneAsync(e => e.Id == id, includes: [e => e.BookSubImages], tracked: false, cancellationToken: cancellationToken);

            if (Book is null)
                return NotFound();

            return Ok(Book);
        }

        [HttpPost("")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Create(CreateBookRequest createBookRequest, CancellationToken cancellationToken)
        {
            var transaction = _context.Database.BeginTransaction();

            Book Book = createBookRequest.Adapt<Book>();

            try
            {
                if (createBookRequest.Img is not null && createBookRequest.Img.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(createBookRequest.Img.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Book_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await createBookRequest.Img.CopyToAsync(stream);
                    }

                    // Save Img in db
                    Book.MainImg = fileName;
                }

                // Save Book in db
                var BookCreated = await _BookRepository.AddAsync(Book, cancellationToken: cancellationToken);
                await _BookRepository.CommitAsync(cancellationToken);

                if (createBookRequest.SubImgs is not null && createBookRequest.SubImgs.Count > 0)
                {
                    foreach (var item in createBookRequest.SubImgs)
                    {
                        // Save Img in wwwroot
                        var fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);
                        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\Book_images", fileName);

                        using (var stream = System.IO.File.Create(filePath))
                        {
                            await item.CopyToAsync(stream);
                        }

                        await _BookSubImageRepository.AddAsync(new()
                        {
                            Img = fileName,
                            BookId = BookCreated.Id,
                        }, cancellationToken: cancellationToken);
                    }

                    await _BookSubImageRepository.CommitAsync(cancellationToken);
                }
                  
                transaction.Commit();

                return CreatedAtAction(nameof(GetOne), new { id = Book.Id }, new
                {
                    success_notifaction = "Add Book Successfully"
                });
            }
            catch (Exception ex)
            {
                // Logging
                _logger.LogError(ex.Message);
                transaction.Rollback();

                // Validation
                return BadRequest(new ErrorModelResponse
                {
                    Code = "Error While Saving the Book",
                    Description = ex.Message,
                });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Edit(int id, UpdateBookRequest updateBookRequest, CancellationToken cancellationToken)
        {
            var BookInDb = await _BookRepository.GetOneAsync(e => e.Id == id, cancellationToken: cancellationToken);
            if (BookInDb is null)
                return NotFound();

            if (updateBookRequest.Img is not null)
            {
                if (updateBookRequest.Img.Length > 0)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(updateBookRequest.Img.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Book_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await updateBookRequest.Img.CopyToAsync(stream);
                    }

                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Book_images", BookInDb.MainImg);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);

                    // Save Img in db
                    BookInDb.MainImg = fileName;
                }
            }

            BookInDb.Name = updateBookRequest.Name;
            BookInDb.Description = updateBookRequest.Description;
            BookInDb.Status = updateBookRequest.Status;
            BookInDb.Discount = updateBookRequest.Discount;
            BookInDb.Price = updateBookRequest.Price;
            BookInDb.Quantity = updateBookRequest.Quantity;
            BookInDb.CategoryId = updateBookRequest.CategoryId;
            BookInDb.AuthorId = updateBookRequest.AuthorId;

            _BookRepository.Update(BookInDb);
            await _BookRepository.CommitAsync(cancellationToken);

            if (updateBookRequest.SubImgs is not null && updateBookRequest.SubImgs.Count > 0)
            {
                var oldBookSubImages = await _BookSubImageRepository.GetAsync(e => e.BookId == id);

                foreach (var item in oldBookSubImages)
                {
                    // Remove old Img in wwwroot
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\Book_images", item.Img);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);

                    _BookSubImageRepository.Delete(item);
                }

                foreach (var item in updateBookRequest.SubImgs)
                {
                    // Save Img in wwwroot
                    var fileName = Guid.NewGuid().ToString() + Path.GetExtension(item.FileName);
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\Book_images", fileName);

                    using (var stream = System.IO.File.Create(filePath))
                    {
                        await item.CopyToAsync(stream);
                    }

                    await _BookSubImageRepository.AddAsync(new()
                    {
                        Img = fileName,
                        BookId = id,
                    }, cancellationToken);
                }

                await _BookSubImageRepository.CommitAsync(cancellationToken);
            }
   
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
        {
            var Book = await _BookRepository.GetOneAsync(e => e.Id == id, includes: [e => e.BookSubImages], cancellationToken: cancellationToken);

            if (Book is null)
                return NotFound();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Book_images", Book.MainImg);
            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);

            foreach (var item in Book.BookSubImages)
            {
                var subImgOldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\Book_images", item.Img);
                if (System.IO.File.Exists(subImgOldPath))
                    System.IO.File.Delete(subImgOldPath);
            }

            _BookRepository.Delete(Book);
            await _BookRepository.CommitAsync(cancellationToken);

            return NoContent();
        }

        [HttpDelete("{BookId}/{img}")]
        [Authorize(Roles = $"{SD.SUPER_ADMIN_ROLE},{SD.ADMIN_ROLE}")]
        public async Task<IActionResult> DeleteSubImg(int BookId, string img, CancellationToken cancellationToken)
        {
            var BookSubImgInDb = await _BookSubImageRepository.GetOneAsync(e => e.BookId == BookId && e.Img == img);

            if (BookSubImgInDb is null)
                return NotFound();

            // Remove old Img in wwwroot
            var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\images\\Book_images", BookSubImgInDb.Img);
            if (System.IO.File.Exists(oldPath))
                System.IO.File.Delete(oldPath);

            _BookSubImageRepository.Delete(BookSubImgInDb);
            await _BookSubImageRepository.CommitAsync(cancellationToken);

            return NoContent();
        }
    }
}