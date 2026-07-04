using System.Data;
using Dapper;
using EczaneApi.Data;
using EczaneApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EczaneApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategoriController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public KategoriController(DapperContext ctx) { _ctx = ctx; }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            using var conn = _ctx.CreateConnection();
            var list = await conn.QueryAsync<Kategori>("KategoriGetAll", commandType: CommandType.StoredProcedure);
            return Ok(list);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var conn = _ctx.CreateConnection();
            var item = await conn.QueryFirstOrDefaultAsync<Kategori>("KategoriGetById",
                new { Id = id }, commandType: CommandType.StoredProcedure);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Kategori k)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("KategoriAdd", new { k.Ad, k.Aciklama },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(Kategori k)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("KategoriUpdate", new { k.Id, k.Ad, k.Aciklama },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("KategoriDelete", new { Id = id },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }
    }
}
