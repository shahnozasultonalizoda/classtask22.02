namespace Domain;

public class Client
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public DateTime BirthDate { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public string? AccountNumber { get; set; }
    public string? AccountType { get; set; }
    public decimal Balance { get; set; }
    public string? Branch { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

}
