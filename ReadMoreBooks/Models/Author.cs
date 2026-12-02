namespace ReadMoreBooks.Models;

internal class Author
{
    public int Id { get; set; }
    public string FirstName { get; set; } = null!;
    public string LastName { get; set; } = null!;
    public string FullName => $"{FirstName} {LastName}";
    public string Email { get; set; } = null!;
    public string? Biography { get; set; }
    public DateOnly DateOfBirth { get; set; }
}
