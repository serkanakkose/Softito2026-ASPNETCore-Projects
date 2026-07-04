using System.Data;
using Dapper;
using EczaneApi.Data;
using EczaneApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EczaneApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IlacController : ControllerBase
    {
        private readonly DapperContext _ctx;
        public IlacController(DapperContext ctx) { _ctx = ctx; }

        [HttpGet("GetAll")]
        public async Task<IActionResult> GetAll()
        {
            using var conn = _ctx.CreateConnection();
            var list = await conn.QueryAsync<Ilac>("IlacGetAll", commandType: CommandType.StoredProcedure);
            return Ok(list);
        }

        [HttpGet("GetById/{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            using var conn = _ctx.CreateConnection();
            var item = await conn.QueryFirstOrDefaultAsync<Ilac>("IlacGetById",
                new { Id = id }, commandType: CommandType.StoredProcedure);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        public async Task<IActionResult> Add(Ilac i)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("IlacAdd",
                new { i.Ad, i.Barkod, i.Fiyat, i.StokAdedi, i.ReceteliMi, i.KategoriId, i.UreticiId },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpPut("Update")]
        public async Task<IActionResult> Update(Ilac i)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("IlacUpdate",
                new { i.Id, i.Ad, i.Barkod, i.Fiyat, i.StokAdedi, i.ReceteliMi, i.KategoriId, i.UreticiId },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpDelete("Delete/{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("IlacDelete", new { Id = id },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }
    }
}
