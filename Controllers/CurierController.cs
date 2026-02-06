using FlyWay.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FlyWay.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CurierController : ControllerBase
    {

        private LicentaDbContext dbContext;

        public CurierController()
        {
            if (dbContext == null)
            {
                dbContext = new LicentaDbContext(new DbContextOptions<LicentaDbContext>());
            }
        }

        [HttpGet("GetCurierParcels/{id}")]
        public ActionResult<IEnumerable<Colet>> GetCurierParcels(String id)
        {
            dbContext.Colets.Load();
            dbContext.Users.Load();

            IQueryable<Colet> query = from colet in dbContext.Colets.Where(x => x.IdCurier == id) select colet;

            List<Colet> coleteOpen = query.ToList();

            return Ok(coleteOpen);
        }


    }
}
