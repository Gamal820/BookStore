using BookStore.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BookStore.DataAccess.EntityConfigurations
{
    public class BookImgEntityTypeConfiguration : IEntityTypeConfiguration<BookSubImage>
    {

        public void Configure(EntityTypeBuilder<BookSubImage> builder)
        {
            builder.HasKey(e => new { e.BookId, e.Img });
        }
    }
}
