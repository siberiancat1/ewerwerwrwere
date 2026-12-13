namespace GymManagement.API.Models;

public class Visit
{
    public Guid Id { get; set; }
    public DateTime DateTime { get; set; }
    public string? Trainer { get; set; }
    public string UserId { get; set; } = string.Empty;
    
    // Foreign key
    public Guid MembershipId { get; set; }
    
    // Navigation
    public Membership Membership { get; set; } = null!;
}
