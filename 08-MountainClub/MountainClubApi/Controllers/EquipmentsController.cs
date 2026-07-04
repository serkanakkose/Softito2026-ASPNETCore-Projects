using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MountainClubApi.Models;

namespace MountainClubApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentsController : ControllerBase
    {
        public readonly ApplicationDbContext dbcontext;

        public EquipmentsController(ApplicationDbContext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        [HttpGet]
        [Route("GetEquipments")]
        public async Task<IEnumerable<Equipments>> GetEquipments()
        {
            return await dbcontext.Equipments.ToListAsync();
        }

        [HttpGet]
        [Route("GetEquipmentsById/{id}")]
        public async Task<Equipments> GetEquipmentsById(int id)
        {
            return await dbcontext.FindAsync<Equipments>(id);
        }
        [HttpPost]
        [Route("AddEquipments")]
        public async Task<Equipments> AddEquipments(Equipments equipments)
        {
            dbcontext.Add(equipments);
            await dbcontext.SaveChangesAsync();
            return equipments;
        }

        [HttpPut]
        [Route("UpdateEquipments/{id}")]
        public async Task<Equipments> UpdateEquipments(Equipments equipments)
        {
            dbcontext.Update(equipments);
            await dbcontext.SaveChangesAsync();
            return equipments;
        }

        [HttpDelete]
        [Route("DeleteEquipments/{id}")]
        public bool DeleteEquipments(int id)
        {
            var islem = false;
            var result = dbcontext.Equipments.Find(id);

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
