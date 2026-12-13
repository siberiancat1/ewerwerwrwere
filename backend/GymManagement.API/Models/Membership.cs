namespace GymManagement.API.Models;

public class Membership
{
    public Guid Id { get; set; }
    public MembershipType Type { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public int TotalVisits { get; set; }
    public int UsedVisits { get; set; }
    public MembershipStatus Status { get; set; }
    
    // Foreign key
    public Guid ClientId { get; set; }
    
    // Navigation
    public Client Client { get; set; } = null!;
    public ICollection<Visit> Visits { get; set; } = new List<Visit>();
}

public enum MembershipType
{
    Monthly,
    Quarterly,
    HalfYearly,
    Yearly,
    Single
}

public enum MembershipStatus
{
    Active,
    Expired,
    Completed,
    Frozen
}
