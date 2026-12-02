namespace ReadMoreBooks.Models;

internal class Book
{
    public int BookId { get; set; }
    public string Title { get; set; } = null!;
    public string ISBN { get; set; } = null!;
    public decimal Price { get; set; }
    public int Pages { get; set; }
    public int PublishedYear { get; set; }
    public bool IsInStock { get; set; }
}
