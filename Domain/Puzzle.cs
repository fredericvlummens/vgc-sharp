namespace Domain;

public class Puzzle(int boardGameId, string name, Category category, string gamePublisher, int numberOfPieces)
    : BoardGame(boardGameId, name, category, gamePublisher)
{
    private int _numberOfPieces = numberOfPieces;

    public int NumberOfPieces
    {
        get => _numberOfPieces;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _numberOfPieces = value;
        }
    }
}