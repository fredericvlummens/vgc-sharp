namespace Domain;

public class Subscription(Member member, DateOnly startDate, DateOnly endDate, decimal fee)
{
    public Member Member => member;
    public DateOnly StartDate => startDate;
    public DateOnly EndDate => endDate;
    public decimal Fee => fee;

    private bool Equals(Subscription other)
    {
        return Member.Equals(other.Member) && StartDate.Equals(other.StartDate);
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((Subscription)obj);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Member, StartDate);
    }
}