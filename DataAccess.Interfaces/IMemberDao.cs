using Domain;

namespace DataAccess.Interfaces;

public interface IMemberDao
{
    IList<Member> GetMembers();
    Member GetMember(int memberId);
    int GetAvailableMemberNo();
    void AddMember(Member member);
}