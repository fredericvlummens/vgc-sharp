namespace Domain;

public class BoardGame(int boardGameId, string name, Category category, string gamePublisher)
{
    private readonly IList<Member> _reservingMembers = new List<Member>();
    
    public int BoardGameId => boardGameId;
    public string Name => name;
    public Category Category => category;
    public string GamePublisher => gamePublisher;

    public void AddReservation(Member member)
    {
        _reservingMembers.Add(member);
    }
    
    public IList<Member> ReservingMembers => _reservingMembers.AsReadOnly();

    private bool Equals(BoardGame other)
    {
        return BoardGameId == other.BoardGameId;
    }

    public override bool Equals(object? obj)
    {
        if (obj is null) return false;
        if (ReferenceEquals(this, obj)) return true;
        if (obj.GetType() != GetType()) return false;
        return Equals((BoardGame)obj);
    }

    public override int GetHashCode()
    {
        return BoardGameId;
    }

}