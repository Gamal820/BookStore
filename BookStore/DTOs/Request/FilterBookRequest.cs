namespace BookStore.DTOs.Request
{
    public record FilterBookRequest(
        string name, decimal? minPrice, decimal? maxPrice, int? categoryId, int? AuthorId, bool lessQuantity, bool isHot
    );
}
