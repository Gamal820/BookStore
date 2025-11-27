using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BookStore.Models
{
    public class Book
    {
        public int Id { get; set; }
        [Required]
        [MinLength(3)]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;
        [MaxLength(1000)]
        public string? Description { get; set; }
        public bool Status { get; set; }
        [Column(TypeName = "decimal(7,2)")]
        public decimal Price { get; set; }


        public decimal Discount { get; set; }
        public int Quantity { get; set; }
        public double Rate { get; set; }
        public string MainImg { get; set; } = string.Empty;
        public long Traffic { get; set; }

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;
        public int AuthorId { get; set; }
        public  Author Author  { get; set; } = null!;
 

        public List<BookSubImage>? BookSubImages { get; set; }

    }
}
