using System.Data;
using Dapper;
using EczaneApi.Data;
using EczaneApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EczaneApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SatisController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public SatisController(DapperContext ctx) { _ctx = ctx; }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            using var conn = _ctx.CreateConnection();
            var list = await conn.QueryAsync<Satis>("SatisGetAll", commandType: CommandType.StoredProcedure);
            return Ok(list);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var conn = _ctx.CreateConnection();
            var item = await conn.QueryFirstOrDefaultAsync<Satis>("SatisGetById",
                new { Id = id }, commandType: CommandType.StoredProcedure);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Satis s)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("SatisAdd",
                new { s.IlacId, s.MusteriId, s.Adet, s.ToplamTutar, s.SatisTarihi },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(Satis s)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("SatisUpdate",
                new { s.Id, s.IlacId, s.MusteriId, s.Adet, s.ToplamTutar, s.SatisTarihi },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("SatisDelete", new { Id = id },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }
    }
}
