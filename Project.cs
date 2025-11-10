namespace ConsoleApp1322;

// Entity 2: Project
public class Project
{
    public int Id { get; set; }
    public string Name { get; set; }
    public ProjectCategory Category { get; set; }
    public decimal Budget { get; set; }
    public int TeamSize { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int Priority { get; set; } // 1-5, where 5 is highest
    public double CompletionPercentage { get; set; }
}
