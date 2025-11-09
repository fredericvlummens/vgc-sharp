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

    public Member AddMember(string name, string firstName)
    {
        int memberNo = daoRoot.GetMemberDao().GetAvailableMemberNo();
        Member member = new(memberNo, name, firstName);
        AddMember(member);
        return member;
    }

    public void AddMember(Member member)
    {
        daoRoot.GetMemberDao().AddMember(member);
    }

    public BoardGame AddBoardGame(string name, Category category, string publisher)
    {
        int gameId = daoRoot.GetBoardGameDao().GetAvailableBoardGameId();
        BoardGame game = new(gameId, name, category, publisher);
        AddBoardGame(game);
        return game;
    }

    public FamilyGame AddFamilyGame(string name, Category category, string publisher, int expectedGameDuration, int numberOfPlayers)
    {
        int gameId = daoRoot.GetBoardGameDao().GetAvailableBoardGameId();
        FamilyGame game = new(gameId, name, category, publisher, expectedGameDuration, numberOfPlayers);
        AddBoardGame(game);
        return game;
    }

    public Puzzle AddPuzzle(string name, Category category, string publisher, int numberOfPieces)
    {
        int gameId = daoRoot.GetBoardGameDao().GetAvailableBoardGameId();
        Puzzle puzzle = new(gameId, name, category, publisher, numberOfPieces);
        AddBoardGame(puzzle);
        return puzzle;
    }

    public Riddle AddRiddle(string name, Category category, string publisher, ComplexityLevel complexityLevel)
    {
        int gameId = daoRoot.GetBoardGameDao().GetAvailableBoardGameId();
        Riddle riddle = new(gameId, name, category, publisher, complexityLevel);
        AddBoardGame(riddle);
        return riddle;
    }

    public void AddBoardGame(BoardGame game)
    {
        daoRoot.GetBoardGameDao().AddBoardGame(game);
    }

    public void ReserveBoardGame(BoardGame boardGame, Member member)
    {
        boardGame.AddReservation(member);
        member.AddReservation(boardGame);
    }
}