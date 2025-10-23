namespace Domain;

public class BoardGame(int boardGameId, string name, Category category, string gamePublisher)
{
    public const int NoBoardGameIdSpecified = -1;
    
    private int _boardGameId = boardGameId;
    private string _name = name;
    private Category _category = category;
    private string _gamePublisher = gamePublisher;
    
    public BoardGame(string name, Category category, string gamePublisher)
        : this(NoBoardGameIdSpecified, name, category, gamePublisher) {}
    
    public int BoardGameId
    {
        get => _boardGameId;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _boardGameId = value;
        }
    }
    public string Name {
        get => _name;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _name = value;
        }
    }

    public Category Category
    {
        get => _category;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _category = value;
        }
    }

    public string GamePublisher
    {
        get => _gamePublisher;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _gamePublisher = value;
        }
    }
}