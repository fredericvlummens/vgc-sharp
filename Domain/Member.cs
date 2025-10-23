namespace Domain;

public class Member(int memberNo, string name, string firstName)
{
    public const int NoMemberNoSpecified = -1;
    
    private int _memberNo = memberNo;
    private string _name = name;
    private string _firstName = firstName;

    public Member(string name, string firstName)
        : this(NoMemberNoSpecified, name, firstName) {}

    public int MemberNo
    {
        get => _memberNo;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _memberNo = value;
        }
    }

    public string Name
    {
        get => _name;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _name = value;
        }
    }

    public string FirstName
    {
        get => _firstName;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _firstName = value;
        }
    }
}