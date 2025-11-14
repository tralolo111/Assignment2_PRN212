namespace AnhTuanWPF.Services;

public interface IAppSession
{
    bool IsAdmin { get; set; }
    int? CustomerId { get; set; }
    string? CustomerEmail { get; set; }
    string? CustomerName { get; set; }
}

public class AppSession : IAppSession
{
    public bool IsAdmin { get; set; }
    public int? CustomerId { get; set; }
    public string? CustomerEmail { get; set; }
    public string? CustomerName { get; set; }
}
