using System;

namespace Infrastructure.Interfaces;

public interface IPlayerService
{
    Task AddPlayerAsync(Player player);
    Task<List<Player>> GetPlayersAsync();
    Task<Player> GetPlayerAsync(int id);
    Task DeletePlayerAsync(int id);
    Task UpdateAsync(Player player);
    Task UpdatePositionAsync(int id, string position);
}
