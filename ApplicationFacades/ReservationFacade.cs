using DataAccess.Interfaces;
using Domain;

namespace ApplicationFacades;

public class ReservationFacade(IDaoRoot daoRoot)
{
    public IList<Member> GetMembers()
    {
        return daoRoot.GetMemberDao().GetMembers();
    }

    public IList<BoardGame> GetBoardGames()
    {
        return daoRoot.GetBoardGameDao().GetBoardGames();
    }

    public void AddMember(Member member)
    {
        daoRoot.GetMemberDao().AddMember(member);
    }

    public void AddBoardGame(BoardGame game)
    {
        daoRoot.GetBoardGameDao().AddBoardGame(game);
    }
}