using System;
using Dapper;
using Infrastructure.Data;
using Infrastructure.Interfaces;

namespace Infrastructure.Services;

public class PlayerService(DapperContext context) : IPlayerService
{
    private readonly DapperContext _context = context;
    public async Task AddPlayerAsync(Player player)
    {
        using var connection = _context.Connection();
        var query = "insert into players(name, birthdate, country, position) values(@name, @birthdate, @country, @position)";
        await connection.ExecuteAsync(query, player);
    }

    public async Task DeletePlayerAsync(int id)
    {
        using var connection = _context.Connection();
        var query = "delete from players where  id=@id";
        await connection.ExecuteAsync(query, new{id});
    }

    public async Task<Player> GetPlayerAsync(int id)
    {
        using var connection = _context.Connection();
        var query = "select * from players where id=@id";
        return await connection.QueryFirstOrDefaultAsync<Player>(query, new {id})??new();
    }

    public async Task<List<Player>> GetPlayersAsync()
    {
        using var connection = _context.Connection();
        var query = "select * from players";
        var players = await connection.QueryAsync<Player>(query);
        return players.ToList();
    }

    public async Task UpdateAsync(Player player)
    {
        using var connection = _context.Connection();
        var query = "update players set name=@name, birthdate=@birthdate, country=@country, position=@position where id=@id";
        await connection.ExecuteAsync(query, player);
    }

    public async Task UpdatePositionAsync(int id, string position)
    {
        using var connection = _context.Connection();
        var query = "update players set position=@position where id=@id";
        await connection.ExecuteAsync(query, new{position, id});
    }
}
