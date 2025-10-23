namespace Domain;

public class FamilyGame(int boardGameId, string name, Category category, string gamePublisher, int expectedGameDuration, int numberOfPlayers)
    : BoardGame(boardGameId, name, category, gamePublisher)
{
    private int _expectedGameDuration = expectedGameDuration;
    private int _numberOfPlayers = numberOfPlayers;

    public int ExpectedGameDuration
    {
        get => _expectedGameDuration;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _expectedGameDuration = value;
        }
    }

    public int NumberOfPlayers
    {
        get => _numberOfPlayers;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _numberOfPlayers = value;
        }
    }
}