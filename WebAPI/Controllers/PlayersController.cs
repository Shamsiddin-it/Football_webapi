using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlayersController(IPlayerService playerService) : ControllerBase
    {
        private readonly IPlayerService service = playerService;

        [HttpGet]
        public async Task<List<Player>> GetPlayersAsync()
        {
            return await service.GetPlayersAsync();
        }

        [HttpPost]
        public async Task AddPlayerAsync(Player player)
        {
            await service.AddPlayerAsync(player);
        }

        [HttpDelete]
        public async Task DeletePlayerAsync(int id)
        {
            await service.DeletePlayerAsync(id);
        }

        [HttpGet("{id:int}")]
        public async Task<Player> GetPlayerAsync(int id)
        {
            return await service.GetPlayerAsync(id);
        }

        [HttpPut]
        public async Task UpdateAsync(Player player)
        {
            await service.UpdateAsync(player);
        }


        [HttpPatch]
        public async Task UpdatePositionAsync(int id, string position)
        {
            await service.UpdatePositionAsync(id, position);
        }
    }
}
