namespace Game.Models;

public class Move
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid GameId { get; set; }
    public Games Game { get; set; } = null!;
    public Guid PlayerId { get; set; }
    public User Player { get; set; } = null!;
    public int Position { get; set; } // 0..8
    public PlayerSymbol Symbol { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}