using System.Data;
using Dapper;
using EczaneApi.Data;
using EczaneApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EczaneApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MusteriController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public MusteriController(DapperContext ctx) { _ctx = ctx; }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            using var conn = _ctx.CreateConnection();
            var list = await conn.QueryAsync<Musteri>("MusteriGetAll", commandType: CommandType.StoredProcedure);
            return Ok(list);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var conn = _ctx.CreateConnection();
            var item = await conn.QueryFirstOrDefaultAsync<Musteri>("MusteriGetById",
                new { Id = id }, commandType: CommandType.StoredProcedure);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Musteri m)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("MusteriAdd",
                new { m.AdSoyad, m.Telefon, m.Email, m.DogumTarihi },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(Musteri m)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("MusteriUpdate",
                new { m.Id, m.AdSoyad, m.Telefon, m.Email, m.DogumTarihi },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("MusteriDelete", new { Id = id },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }
    }
}
