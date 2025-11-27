namespace BookStore.DTOs.Response
{
    public class FilterBookResponse
    {
        public string? Name { get; set; }
        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
        public int? AuthorId { get; set; }
        public bool LessQuantity { get; set; }
        public bool IsHot { get; set; }
    }
}
