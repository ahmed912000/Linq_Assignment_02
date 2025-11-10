namespace ConsoleApp1322;

// Relationship Entity 2: BookLoan (Relationship between Employee and Book)
public class BookLoan
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int BookId { get; set; }
    public DateTime LoanDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public bool IsReturned { get; set; }
    public decimal? LateFee { get; set; }
}
