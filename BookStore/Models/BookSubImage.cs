namespace BookStore.Models
{
    public class BookSubImage
    {
           public int BookId { get; set; }
        public Book Book { get; } = null!;
        public string Img { get; set; } = string.Empty;

    }
}