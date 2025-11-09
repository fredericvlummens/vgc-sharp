using Common;

namespace Domain;

public class Member
{
    private readonly IDictionary<DateOnly, Subscription> _subscriptions = new Dictionary<DateOnly, Subscription>();
    private readonly IList<BoardGame> _reservedBoardGames = new List<BoardGame>();

    public Member(int memberNo, string name, string firstName)
    {
        ArgumentNullException.ThrowIfNull(memberNo);
        MemberNo = memberNo;

        ArgumentNullException.ThrowIfNull(name);
        Name = name;
        
        ArgumentNullException.ThrowIfNull(firstName);
        FirstName = firstName;
    }
    
    public int MemberNo { get; }

    public string Name { get; }

    public string FirstName { get; }
    
    public string FullName => $"{Name} {FirstName}";

    public void Subscribe(DateOnly startDate, int months, decimal fee)
    {
        try
        {
            Subscription subscription = new(this, startDate, startDate.AddMonths(months).AddDays(-1), fee);
            _subscriptions.Add(startDate, subscription);
        }
        catch (ArgumentException)
        {
            throw new VgcException($"Subscription for {startDate} already exists");
        }
    }
    
    public IDictionary<DateOnly, Subscription> Subscriptions => _subscriptions.AsReadOnly();

    public void AddReservation(BoardGame game)
    {
        _reservedBoardGames.Add(game);
    }
    
    public IList<BoardGame> ReservedBoardGames => _reservedBoardGames.AsReadOnly();

    private bool Equals(Member other)
    {
        return MemberNo == other.MemberNo;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        return obj.GetType() == GetType() && Equals((Member)obj);
    }

    public override int GetHashCode()
    {
        return MemberNo;
    }
    
}