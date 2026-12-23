namespace GymSystem.Models;

public class Member : GymUser
{
    public DateTime JoinDate { get; set; }
    public string? Photo { get; set; }

    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}
