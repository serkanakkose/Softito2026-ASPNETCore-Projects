using System.Data;
using Dapper;
using EczaneApi.Data;
using EczaneApi.Models;
using Microsoft.AspNetCore.Mvc;

namespace EczaneApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly DapperContext _ctx;

        public AuthController(DapperContext ctx) { _ctx = ctx; }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(Kullanici k)
        {
            using var conn = _ctx.CreateConnection();
            await conn.ExecuteAsync("RegisterKullanici",
                new { k.AdSoyad, k.Email, k.Sifre },
                commandType: CommandType.StoredProcedure);
            return Ok();
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(Kullanici k)
        {
            using var conn = _ctx.CreateConnection();
            var user = await conn.QueryFirstOrDefaultAsync<Kullanici>("LoginKullanici",
                new { k.Email, k.Sifre },
                commandType: CommandType.StoredProcedure);

            if (user != null) return Ok(user);
            return BadRequest("Email veya şifre hatalı");
        }
    }
}
