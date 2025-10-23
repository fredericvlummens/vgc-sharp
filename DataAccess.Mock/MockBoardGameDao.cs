using Common;
using DataAccess.Interfaces;
using Domain;

namespace DataAccess.Mock;

public class MockBoardGameDao
    : IBoardGameDao
{
    private readonly IList<BoardGame> _boardGames =
    [
        new BoardGame(1, "Catan", Category.FamilyGame, "Kosmos"),
        new BoardGame(2, "Ticket to Ride", Category.NotSpecified, "Days of Wonder"),
        new Riddle(3, "Einstein’s Riddle", Category.Riddle, "ThinkFun", ComplexityLevel.Hard),
        new Riddle(4, "The Missing Dollar", Category.Riddle, "BrainBox", ComplexityLevel.Medium),
        new Puzzle(5, "Ravensburger 1000-piece Landscape", Category.Puzzle, "Ravensburger", 1000),
        new Puzzle(6, "LEGO 3D Globe Puzzle", Category.Puzzle, "LEGO", 540),
        new FamilyGame(7, "Monopoly", Category.FamilyGame, "Hasbro", 90, 6),
        new FamilyGame(8, "Carcassonne", Category.FamilyGame, "Hans im Glück", 45, 5),
        new BoardGame(9, "Risk", Category.FamilyGame, "Hasbro"),
        new Riddle(10, "Sherlock Holmes Logic Mystery", Category.Riddle, "Gibsons", ComplexityLevel.Hard),
        new Puzzle(11, "Starry Night 2000-piece", Category.Puzzle, "Clementoni", 2000),
        new BoardGame(12, "Cluedo", Category.FamilyGame, "Hasbro"),
        new FamilyGame(13, "Uno", Category.FamilyGame, "Mattel", 20, 10),
        new FamilyGame(14, "Dixit", Category.FamilyGame, "Libellud", 30, 6),
        new Riddle(15, "The River Crossing Problem", Category.Riddle, "SmartGames", ComplexityLevel.Medium),
        new Puzzle(16, "Rubik’s Cube", Category.Puzzle, "Rubik’s", 6),
        new Riddle(17, "The Two Doors Logic Puzzle", Category.Riddle, "MindWare", ComplexityLevel.Easy),
        new BoardGame(18, "Pandemic", Category.FamilyGame, "Z-Man Games"),
        new FamilyGame(19, "Guess Who?", Category.FamilyGame, "Hasbro", 15, 2),
        new Puzzle(20, "3D Eiffel Tower Puzzle", Category.Puzzle, "Wrebbit", 816)
    ];
    
    internal MockBoardGameDao() {}

    public IList<BoardGame> GetBoardGames()
    {
        return _boardGames.AsReadOnly();
    }

    public BoardGame GetBoardGame(int boardGameId)
    {
        return GetBoardGames().FirstOrDefault(b => b.BoardGameId == boardGameId, null);
    }

    public void AddBoardGame(BoardGame boardGame)
    {
        if (boardGame.BoardGameId == BoardGame.NoBoardGameIdSpecified)
        {
            boardGame.BoardGameId = _boardGames.Count + 1;
        }
        
        if (_boardGames.Any(b => b.BoardGameId == boardGame.BoardGameId))
        {
            throw new VgcException("Board game already exists");    
        }
        
        _boardGames.Add(boardGame);
    }
}