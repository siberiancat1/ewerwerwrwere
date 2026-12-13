namespace GymManagement.API.Models;

public class Client
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public ClientStatus Status { get; set; }
    
    // Navigation
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}

public enum ClientStatus
{
    Active,
    Inactive,
    Blocked
}
