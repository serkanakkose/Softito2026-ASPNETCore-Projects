using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MountainClubApi.Models;
using MountainClubApi.Models.projectbridgeapi.Models;

namespace MountainClubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpeditionsController : ControllerBase
    {
        public readonly ApplicationDbContext dbcontext;


    public ExpeditionsController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        [Route("GetExpeditions")]
        public async Task<IEnumerable<Expeditions>> GetExpeditions()
        {
            return await dbcontext.Expeditions.ToListAsync();
        }

        [HttpGet]
        [Route("GetExpeditionsById/{id}")]
        public async Task<Expeditions> GetExpeditionsById(int id)
        {
            return await dbcontext.FindAsync<Expeditions>(id);
        }

        [HttpPost]
        [Route("AddExpeditions")]
        public async Task<Expeditions> AddExpeditions(Expeditions expeditions)
        {
            dbcontext.Add(expeditions);
            await dbcontext.SaveChangesAsync();
            return expeditions;
        }

        [HttpPut]
        [Route("UpdateExpeditions/{id}")]
        public async Task<Expeditions> UpdateExpeditions(Expeditions expeditions)
        {
            dbcontext.Update(expeditions);
            await dbcontext.SaveChangesAsync();
            return expeditions;
        }

        [HttpDelete]
        [Route("DeleteExpeditions/{id}")]
        public bool DeleteExpeditions(int id)
        {
            var islem = false;
            var result = dbcontext.Expeditions.Find(id);

            if (result != null)
            {
                islem = true;
                dbcontext.Remove(result);
                dbcontext.SaveChanges();
            }
            else
            {
                return islem;
            }

            return islem;
        }
    }


}
