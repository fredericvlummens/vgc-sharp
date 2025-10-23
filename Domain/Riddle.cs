namespace Domain;

public class Riddle(int boardGameId, string name, Category category, string gamePublisher, ComplexityLevel complexityLevel)
    : BoardGame(boardGameId, name, category, gamePublisher)
{
    private ComplexityLevel _complexityLevel = complexityLevel;
    
    public ComplexityLevel ComplexityLevel
    {
        get => _complexityLevel;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            _complexityLevel = value;
        } 
    }
}