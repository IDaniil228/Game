using Game.DTOs;
using Game.DTOs.Game;
using Game.Models;
using Game.Repositories;

namespace Game.Services;

public class GameService : IGameService
{
    private static readonly int[][] WinLines =
    {
        new[]{0,1,2}, new[]{3,4,5}, new[]{6,7,8}, 
        new[]{0,3,6}, new[]{1,4,7}, new[]{2,5,8},
        new[]{0,4,8}, new[]{2,4,6}           
    };

    private readonly IUnitOfWork _uow;

    public GameService(IUnitOfWork uow) => _uow = uow;

    public async Task<GameDto> CreateAsync(Guid userId)
    {
        var user = await _uow.Users.GetByIdAsync(userId);
        if (user == null) return null;

        var game = new Games
        {
            PlayerXId = userId,
            PlayerX = user,
            Status = GameStatus.WaitingForPlayers
        };

        await _uow.Games.AddAsync(game);
        await _uow.SaveChangesAsync();
        return game.ToDto();
    }

    public async Task<GameDto?> JoinAsync(Guid gameId, Guid userId)
    {
        var game = await _uow.Games.GetByIdAsync(gameId);

        if (game == null || game.Status != GameStatus.WaitingForPlayers) return null;
        if (game.PlayerXId == userId) return null;

        var user = await _uow.Users.GetByIdAsync(userId);

        game.PlayerOId = userId;
        game.PlayerO = user;
        game.Status = GameStatus.InProgress;

        await _uow.SaveChangesAsync();
        return game.ToDto();
    }

    public async Task<GameDto?> GetAsync(Guid gameId)
    {
        var game = await _uow.Games.GetByIdAsync(gameId);
        return game?.ToDto();
    }

    public async Task<IEnumerable<GameDto>> GetActiveAsync()
    {
        var games = await _uow.Games.FindAsync(g =>
            g.Status == GameStatus.WaitingForPlayers || g.Status == GameStatus.InProgress);
        return games.Select(g => g.ToDto());
    }

    public async Task<(GameDto?, string?)> MakeMoveAsync(Guid gameId, Guid userId, int position)
    {
        if (position < 0 || position > 8) return (null, "Invalid position");

        var game = await _uow.Games.GetWithPlayersAndMovesAsync(gameId);

        if (game == null) return (null, "Game not found");
        if (game.Status != GameStatus.InProgress) return (null, "Game is not in progress");

        var isX = game.PlayerXId == userId;
        var isO = game.PlayerOId == userId;
        if (!isX && !isO) return (null, "You are not a player in this game");

        var expected = game.CurrentTurn;
        if ((expected == PlayerSymbol.X && !isX) || (expected == PlayerSymbol.O && !isO))
            return (null, "Not your turn");

        if (game.Board[position] != '-') return (null, "Cell already taken");

        var board = game.Board.ToCharArray();
        board[position] = expected == PlayerSymbol.X ? 'X' : 'O';
        game.Board = new string(board);

        await _uow.Moves.AddAsync(new Move
        {
            GameId = game.Id,
            PlayerId = userId,
            Position = position,
            Symbol = expected
        });

        var symbolChar = expected == PlayerSymbol.X ? 'X' : 'O';
        var winnerLine = WinLines.FirstOrDefault(line => line.All(i => game.Board[i] == symbolChar));

        if (winnerLine != null)
        {
            game.Status = expected == PlayerSymbol.X ? GameStatus.XWon : GameStatus.OWon;
            game.WinnerId = userId;
            game.FinishedAt = DateTime.UtcNow;
        }
        else if (!game.Board.Contains('-')) 
        {
            game.Status = GameStatus.Draw;
            game.FinishedAt = DateTime.UtcNow;
        }
        else
        {
            game.CurrentTurn = expected == PlayerSymbol.X ? PlayerSymbol.O : PlayerSymbol.X;
        }

        await _uow.SaveChangesAsync();

        return (game.ToDto(), null);
    }
}