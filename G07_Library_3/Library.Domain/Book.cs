namespace Library.Domain;

public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Annotation { get; set; }
    public decimal Price { get; set; }
    public Category Category { get; set; } = null!;
    public ICollection<Author> Authors { get; set; } = new List<Author>();
}