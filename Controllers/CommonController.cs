using Microsoft.AspNetCore.Mvc;

using FlyWay.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;
using System.Text.Json.Serialization;
using System.Text.Json;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.AspNetCore.Identity.Data;

namespace FlyWay.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class CommonController : ControllerBase
    {
        private LicentaDbContext dbContext;

        public CommonController()
        {
            if (dbContext == null)
            {
                dbContext = new LicentaDbContext(new DbContextOptions<LicentaDbContext>());
            }

        }

        // http://localhost:5115/Common/GetParcel/{id}
        [HttpGet("GetParcel/{id}")]
        public ActionResult<IEnumerable<Colet>> GetParcel(int id)
        {
            dbContext.Colets.Load();
            dbContext.Users.Load();
            dbContext.Miscaris.Load();

            IQueryable<Colet> query = from colet in dbContext.Colets select colet;
            query = query.Where(c => c.Awb == id);

            // query.Include(x => x.IdCurierNavigation);

            List<Colet> coletCautat = query.ToList();

            // return coleteOpen.ToArray();
            // return query.ToArray();
            // return coleteOpen;
            return Ok(coletCautat);
        }

        [HttpGet("GetMiscari/{id}")]
        public ActionResult<IEnumerable<Colet>> GetParcelMovements(int id)
        {
            dbContext.Colets.Load();
            //dbContext.Users.Load();
            dbContext.Miscaris.Load();
            //dbContext.TipMiscares.Load();

            IQueryable<long> coletAwb = from colet in dbContext.Colets.Where(x => x.Awb == id)
                                           select colet.Awb;
            
            IQueryable<Miscari> query_miscari = from miscare in dbContext.Miscaris
                                                select miscare;

            List<Miscari> miscariCautate = query_miscari.Where
                                           (x => coletAwb.Contains(x.Awb)).ToList();

            return new JsonResult(miscariCautate, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true
            });
        }

        [HttpPost("createParcel/{expeditorNume}/{expeditorAdresa}/{expeditorCNP}/{expeditorTelefon}/{destinatarNume}/{destinatarAdresa}/{destinatarCNP}/{destinatarTelefon}/{descriere}/{greutate}/{fragil}/{pret}")]
        public void CreateParcel(
    string expeditorNume, string expeditorAdresa, string expeditorCNP, string expeditorTelefon,
    string destinatarNume, string destinatarAdresa, string destinatarCNP, string destinatarTelefon,
    string descriere, float greutate, bool fragil, float pret)
        {
            Colet newColet = new Colet();
            
            var lastAwb = dbContext.Colets.Any() ? dbContext.Colets.Max(c => c.Awb) : 10000;
            newColet.Awb = lastAwb + 1;

            newColet.ExpeditorNume = expeditorNume;
            newColet.ExpeditorAdresa = expeditorAdresa;
            newColet.ExpeditorCnp = expeditorCNP;
            newColet.ExpeditorTelefon = expeditorTelefon;
            newColet.DestinatarNume = destinatarNume;
            newColet.DestinatarAdresa = destinatarAdresa;
            newColet.DestinatarCnp = destinatarCNP;
            newColet.DestinatarTelefon = destinatarTelefon;
            newColet.Descriere = descriere;
            newColet.Greutate = (decimal)greutate;
            newColet.Fragil = (sbyte)(fragil ? 1 : 0);
            newColet.Pret = (decimal)pret;
            newColet.Status = 0;
            newColet.IdCurier = null;
            newColet.IdCurierNavigation = null;
            

            dbContext.Colets.Add(newColet);
            dbContext.SaveChangesAsync();

        }

        [HttpPost("login/{username}/{password}")]
        public async Task<IActionResult> Login(String username,String password)
        {
            var user = await dbContext.Users.FirstOrDefaultAsync(u => u.Username == username);

            if (user == null || user.IsActive!=1 || (password != user.Password))
            {
                return Unauthorized(new { message = "Invalid username or password" });
            }

            HttpContext.Session.SetString("username", user.Username);

            return Ok(new { message = "Login successful", username = user.Username , isAdmin = user.IsAdmin});
        }

        [HttpGet("profile")]
        public IActionResult Profile()
        {
            var username = HttpContext.Session.GetString("username");
            var isAdmin = HttpContext.Session.GetString("isAdmin");

            if (string.IsNullOrEmpty(username))
            {
                return Unauthorized(new { message = "Session expired or user not logged in" });
            }

            return Ok(new { message = "Welcome back!", username, isAdmin });
        }

        [HttpPost("logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear(); 
            return Ok(new { message = "Logged out successfully" });
        }


        [HttpPut("changePassword/{username}/{password}/{newPassword}")]
        public async Task<IActionResult> changePassword(string username, string password, string newPassword)
        {
            dbContext.Users.Load();

            var user = await dbContext.Users.FindAsync(username);
            if (user == null)
            {
                return NotFound();
            }

            if (password != user.Password)
            {
                return Unauthorized("Wrong password entered");
            }

            user.Password = newPassword;

            await dbContext.SaveChangesAsync();
            return Ok("Password Changed Successfuly");
        }


    }
}
