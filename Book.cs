namespace ConsoleApp1322;

// Entity 3: Book
public class Book
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Author { get; set; }
    public BookGenre Genre { get; set; }
    public decimal Price { get; set; }
    public int Pages { get; set; }
    public bool IsAvailable { get; set; }
    public DateTime PublicationDate { get; set; }
    public double Rating { get; set; } // 0.0 - 5.0
    public int CopiesInStock { get; set; }
}
