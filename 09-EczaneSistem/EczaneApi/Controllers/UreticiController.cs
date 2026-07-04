using System.Data;
using Dapper;
using EczaneApi.Data;
using EczaneApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EczaneApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UreticiController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public UreticiController(DapperContext ctx) { _ctx = ctx; }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            using var conn = _ctx.CreateConnection();
            var list = await conn.QueryAsync<Uretici>("UreticiGetAll", commandType: CommandType.StoredProcedure);
            return Ok(list);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var conn = _ctx.CreateConnection();
            var item = await conn.QueryFirstOrDefaultAsync<Uretici>("UreticiGetById",
                new { Id = id }, commandType: CommandType.StoredProcedure);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Uretici u)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("UreticiAdd", new { u.Ad, u.Ulke, u.Telefon },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(Uretici u)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("UreticiUpdate", new { u.Id, u.Ad, u.Ulke, u.Telefon },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("UreticiDelete", new { Id = id },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }
    }
}
