using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MountainClubApi.Models;
using projectbridgeapi.Models;

namespace MountainClubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClimbersController : ControllerBase
    {
        public readonly ApplicationDbContext dbcontext;


    public ClimbersController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        [Route("GetClimbers")]
        public async Task<IEnumerable<Climbers>> GetClimbers()
        {
            return await dbcontext.Climbers.ToListAsync();
        }

        [HttpGet]
        [Route("GetClimbersById/{id}")]
        public async Task<Climbers> GetClimbersById(int id)
        {
            return await dbcontext.FindAsync<Climbers>(id);
        }

        [HttpPost]
        [Route("AddClimbers")]
        public async Task<Climbers> AddClimbers(Climbers climbers)
        {
            dbcontext.Add(climbers);
            await dbcontext.SaveChangesAsync();
            return climbers;
        }

        [HttpPut]
        [Route("UpdateClimbers/{id}")]
        public async Task<Climbers> UpdateClimbers(Climbers climbers)
        {
            dbcontext.Update(climbers);
            await dbcontext.SaveChangesAsync();
            return climbers;
        }

        [HttpDelete]
        [Route("DeleteClimbers/{id}")]
        public bool DeleteClimbers(int id)
        {
            var islem = false;
            var result = dbcontext.Climbers.Find(id);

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
