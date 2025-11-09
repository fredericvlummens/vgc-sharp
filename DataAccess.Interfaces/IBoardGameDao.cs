using Domain;

namespace DataAccess.Interfaces;

public interface IBoardGameDao
{
    IList<BoardGame> GetBoardGames();
    BoardGame GetBoardGame(int boardGameId);
    int GetAvailableBoardGameId();
    void AddBoardGame(BoardGame boardGame);
}