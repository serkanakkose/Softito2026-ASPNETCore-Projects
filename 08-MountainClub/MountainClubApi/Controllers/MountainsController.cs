using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MountainClubApi.Models;

namespace MountainClubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MountainsController : ControllerBase
    {
        private readonly ApplicationDbContext dbcontext;

        public MountainsController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        // GET ALL
        [HttpGet]
        [Route("GetMountains")]
        public async Task<IEnumerable<Mountains>> GetMountains()
        {
            return await dbcontext.Mountains.ToListAsync();
        }

        // GET BY ID
        [HttpGet]
        [Route("GetMountainsById/{id}")]
        public async Task<Mountains> GetMountainsById(int id)
        {
            return await dbcontext.Mountains.FindAsync(id);
        }

        // CREATE
        [HttpPost]
        [Route("AddMountains")]
        public async Task<Mountains> AddMountains(Mountains mountain)
        {
            dbcontext.Mountains.Add(mountain);
            await dbcontext.SaveChangesAsync();
            return mountain;
        }

        // UPDATE
        [HttpPut]
        [Route("UpdateMountains/{id}")]
        public async Task<Mountains> UpdateMountains(int id, Mountains mountain)
        {
            var existing = await dbcontext.Mountains.FindAsync(id);

            if (existing != null)
            {
                existing.MountainName = mountain.MountainName;
                existing.Height = mountain.Height;
                existing.Country = mountain.Country;

                await dbcontext.SaveChangesAsync();
            }

            return existing;
        }

        // DELETE
        [HttpDelete]
        [Route("DeleteMountains/{id}")]
        public async Task<bool> DeleteMountains(int id)
        {
            var mountain = await dbcontext.Mountains.FindAsync(id);

            if (mountain != null)
            {
                dbcontext.Mountains.Remove(mountain);
                await dbcontext.SaveChangesAsync();
                return true;
            }

            return false;
        }
    }
}