using Domain;

namespace DataAccess.Interfaces;

public interface IBoardGameDao
{
    public IList<BoardGame> GetBoardGames();
    public BoardGame GetBoardGame(int boardGameId);
    void AddBoardGame(BoardGame boardGame);
}