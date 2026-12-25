namespace BookNLayer.Domain.Features.BookFeature;

public class BookRequest
{
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int AuthorId { get; set; }
}

public class BookPatchRequest
{
    public string? Title { get; set; }
    public decimal? Price { get; set; }
    public int? AuthorId { get; set; }
}
