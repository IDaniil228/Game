namespace Game.Models;

public enum GameStatus
{
    WaitingForPlayers,
    InProgress,
    Draw,
    XWon,
    OWon,
    Abandoned
}

public enum PlayerSymbol
{
    X = 1,
    O = 2
}

public class Games
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid PlayerXId { get; set; }
    public User PlayerX { get; set; } = null!;

    public Guid? PlayerOId { get; set; }
    public User? PlayerO { get; set; }

    // 9 символов: '-' пусто, 'X', 'O'
    public string Board { get; set; } = "---------";

    public PlayerSymbol CurrentTurn { get; set; } = PlayerSymbol.X;
    public GameStatus Status { get; set; } = GameStatus.WaitingForPlayers;

    public Guid? WinnerId { get; set; }
    public User? Winner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? FinishedAt { get; set; }

    public ICollection<Move> Moves { get; set; } = new List<Move>();
}