using Common;
using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Mock;

public class MockMemberDao
    : IMemberDao
{
    private readonly IList<Member> _members =
    [
        new(1, "Smith", "Emma"),
        new(2, "Johnson", "Liam"),
        new(3, "Williams", "Olivia"),
        new(4, "Brown", "Noah"),
        new(5, "Jones", "Ava"),
        new(6, "Garcia", "Ethan"),
        new(7, "Miller", "Sophia"),
        new(8, "Davis", "Lucas"),
        new(9, "Rodriguez", "Isabella"),
        new(10, "Martinez", "Mason")
    ];
    
    internal MockMemberDao() {}
    
    public IList<Member> GetMembers()
    {
        return _members.AsReadOnly();
    }

    public Member GetMember(int memberNo)
    {
        return _members.FirstOrDefault(m => m.MemberNo == memberNo, null);
    }

    public void AddMember(Member member)
    {
        if (member.MemberNo == Member.NoMemberNoSpecified)
        {
            member.MemberNo = _members.Count + 1;
        }

        if (_members.Any(m => m.MemberNo == member.MemberNo))
        {
            throw new VgcException("Member with this number already exists");
        }
        
        _members.Add(member);
    }
}