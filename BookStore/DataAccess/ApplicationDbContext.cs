using BookStore.DataAccess.EntityConfigurations;
using BookStore.Models;

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace BookStore.APIV9.DataAccess
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
        {
        }

        public DbSet<Author>  Authors { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book>  Books { get; set; }
        
        public DbSet<BookSubImage>  bookSubImages { get; set; }
        public DbSet<ApplicationUserOTP> ApplicationUserOTPs { get; set; }
        public DbSet<Promotion> Promotions { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<FavoriteBook> FavoriteBooks { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookImgEntityTypeConfiguration).Assembly);

            base.OnModelCreating(modelBuilder);
        }

    }
}