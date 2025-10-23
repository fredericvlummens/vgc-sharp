using Domain;

namespace DataAccess.Interfaces;

public interface IMemberDao
{
    IList<Member> GetMembers();
    Member GetMember(int memberId);
    void AddMember(Member member);
}