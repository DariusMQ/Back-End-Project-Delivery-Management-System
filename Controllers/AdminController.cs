using Microsoft.AspNetCore.Mvc;

using FlyWay.API.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics.Contracts;
using System.Text.Json.Serialization;
using System.Text.Json;

namespace flyway.api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class AdminController : ControllerBase
    {
        private LicentaDbContext dbContext;

        public AdminController()
        {
            if (dbContext == null)
            {
                dbContext = new LicentaDbContext(new DbContextOptions<LicentaDbContext>());
            }

        }

        //[HttpPost("SetCurier")]
        //// API 1 + 5
        //public IEnumerable<WeatherForecast> SetCurier()
        //{
        //    return Enumerable.Range(1, 5).Select(index => new WeatherForecast
        //    {
        //        Date = DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
        //        TemperatureC = Random.Shared.Next(-20, 55),
        //        Summary = Summaries[Random.Shared.Next(Summaries.Length)]
        //    })
        //    .ToArray();
        //}

        //
        // http://localhost:5115/Admin/GetOpenParcels
        //
        [HttpGet("GetOpenParcels")]
        // API 2
        //  public IEnumerable<Colet> GetOpenParcels()
        public ActionResult<IEnumerable<Colet>> GetOpenParcels()
        {
            dbContext.Colets.Load();
            dbContext.Users.Load();
            dbContext.Miscaris.Load();

            IQueryable<Colet> query = from colet in dbContext.Colets select colet;
            // query = query.Where(c => c.Status == 1);

            // query.Include(x => x.IdCurierNavigation);


            List<Colet> coleteOpen = query.ToList();

            // return coleteOpen.ToArray();
            // return query.ToArray();
            // return coleteOpen;
            return Ok(coleteOpen);
        }


        [HttpGet("GetArhivaMiscari/{id}")]
        public ActionResult<IEnumerable<Colet>> GetArchivedMovements(int id)
        {
            dbContext.Colets.Load();
            dbContext.Users.Load();
            dbContext.ArhivaMiscaris.Load();
            dbContext.TipMiscares.Load();

            IQueryable<Colet> _colet = from colet in dbContext.Colets.Where(x => x.Awb == id)
                                        select colet;

            IQueryable<long> coletAwb = from colet in dbContext.Colets.Where(x => x.Awb == id)
                                      select colet.Awb;

            IQueryable<ArhivaMiscari> query_miscari = from miscare in dbContext.ArhivaMiscaris
                                                      select miscare;

            List<ArhivaMiscari> miscariArhivate = query_miscari.Where
                                            (x => coletAwb.Contains(x.Awb)).ToList();

            List<Miscari> miscariCautate = new List<Miscari>();

            foreach ( ArhivaMiscari miscareArhivata in miscariArhivate) {
                Miscari aux = new Miscari();

                aux.Id = miscareArhivata.Id;
                aux.Awb = miscareArhivata.Awb;
                aux.IdCurier = miscareArhivata.IdEfectuator;
                aux.IdTipMiscare = miscareArhivata.IdMiscare;
                aux.DataOra = miscareArhivata.DataOra;

                aux.AwbNavigation = _colet.ElementAt(0);
                aux.IdCurierNavigation = (from user in dbContext.Users.Where(x => x.Username == aux.IdCurier)
                                          select user).ElementAt(0);
                aux.IdTipMiscareNavigation = (from tip in dbContext.TipMiscares.Where
                                              (x => x.IdTipMiscare == aux.IdTipMiscare)
                                              select tip).ElementAt(0);

                miscariCautate.Add(aux);
            }

            return new JsonResult(miscariCautate, new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles,
                WriteIndented = true 
            });
        }


        [HttpPut("update/{awb}/{status}/{idCurier}/{idAdmin}")]
        public async Task<IActionResult> UpdateColet(long awb, int status, string idCurier,string? idAdmin)
        {
            dbContext.Miscaris.Load();
            dbContext.TipMiscares.Load();
            dbContext.ArhivaMiscaris.Load();


            var colet = await dbContext.Colets.FindAsync(awb);
            if (colet == null)
            {
                return NotFound();
            }

            if (colet.Status == 7 || colet.Status == 8)
            {
                return Conflict(new { message = "Coletele livrate sau abandonate nu pot fi editate de admin" });
            }

            colet.Status = (short)status;
            colet.IdCurier = idCurier;
            colet.IdCurierNavigation = await dbContext.Users.FindAsync(idCurier);

            Miscari miscare = new Miscari();

            var lastId = dbContext.Miscaris.Any() ? dbContext.Miscaris.Max(m => m.Id) : 10;

            miscare.Id = lastId + 1;
            miscare.Awb = awb;
            miscare.AwbNavigation = colet;
            miscare.DataOra = DateTime.Now;

            if(idAdmin == "null")
            {
                miscare.IdCurier = idCurier;
                miscare.IdTipMiscare = status + 1;
                miscare.IdCurierNavigation = colet.IdCurierNavigation;
                miscare.IdTipMiscareNavigation = await dbContext.TipMiscares.FindAsync(miscare.IdTipMiscare);
            }
            else
            {
                miscare.IdCurier = idAdmin;
                miscare.IdTipMiscare = status + 1;
                miscare.IdCurierNavigation = await dbContext.Users.FindAsync(idAdmin);
                miscare.IdTipMiscareNavigation = await dbContext.TipMiscares.FindAsync(miscare.IdTipMiscare);
            }

            dbContext.Miscaris.Add(miscare);

            await dbContext.SaveChangesAsync();

            if (miscare.IdTipMiscare == 8 || miscare.IdTipMiscare == 9)
            {
                List<Miscari> listaTransferArhiva = (from m in dbContext.Miscaris.Where(x => x.Awb == awb)
                                                     select m).ToList<Miscari>();

                List<ArhivaMiscari> listaMiscariArhivate = new List<ArhivaMiscari>();

                var arhivaId = dbContext.ArhivaMiscaris.Any() ? dbContext.ArhivaMiscaris.Max(m => m.Id) + 1 : 10;

                foreach (Miscari m in listaTransferArhiva)
                {
                    ArhivaMiscari miscareArhivata = new ArhivaMiscari();

                    miscareArhivata.Id = arhivaId; arhivaId++;
                    miscareArhivata.Awb = m.Awb;
                    miscareArhivata.IdEfectuator = m.IdCurier;
                    miscareArhivata.IdMiscare = m.IdTipMiscare;
                    miscareArhivata.DataOra = m.DataOra;

                    listaMiscariArhivate.Add(miscareArhivata);
                }

                dbContext.Miscaris.Remove(miscare);
                listaTransferArhiva.Remove(miscare);
                miscare = null;

                dbContext.ArhivaMiscaris.AddRange(listaMiscariArhivate);
                dbContext.Miscaris.RemoveRange(listaTransferArhiva);
            }

            dbContext.SaveChanges();

            return Ok(colet);
        }

        [HttpGet("GetCurieri")]
        public ActionResult<IEnumerable<User>> GetCurieri()
        {
            dbContext.Users.Load();

            IQueryable<User> query = from user in 
                                 dbContext.Users.Where(x => x.IsAdmin!=1 && x.IsActive==1)
                                     select user;

            List<User> useri = query.ToList();

            return Ok(useri);
        }

        [HttpGet("GetUsers")]
        public ActionResult<IEnumerable<User>> GetUsers()
        {
            dbContext.Users.Load();

            IQueryable<User> query = from user in dbContext.Users select user;

            List<User> useri = query.ToList();

            return Ok(useri);
        }

        [HttpGet("GetUser/{id}")]
        public ActionResult<IEnumerable<User>> GetUser(string id)
        {
            dbContext.Users.Load();

            IQueryable<User> query = from user in dbContext.Users.Where(x => x.Username == id) select user;

            List<User> useri = query.ToList();

            return Ok(useri);
        }

        [HttpPut("updateUser/{username}/{password}/{name}/{isAdmin}/{isactive}")]
        public async Task<IActionResult> updateUser(string username, string password, string name,
                                                    sbyte isAdmin, sbyte isActive)
        {

            dbContext.Users.Load();

            var user = await dbContext.Users.FindAsync(username);
            if (user == null)
            {
                return NotFound();
            }

            if(isActive==0&&isAdmin==0){

                int adminiActivi = (from u in dbContext.Users.Where(x => x.IsActive != 0 && x.IsAdmin != 0)
                                    select u).Count();

                if (adminiActivi <= 1) return Conflict(new { message = "At least one active admin is required. Update rejected." }); ; }

            user.Password = password;
            user.Name = name;
            user.IsAdmin = isAdmin;
            user.IsActive = isActive;

            await dbContext.SaveChangesAsync();
            return Ok(user);
        }

        [HttpPost("createUser/{username}/{password}/{name}/{isAdmin}/{isactive}")]
        public async Task<IActionResult> createUser(string username, string password, string name,
                                                    sbyte isAdmin, sbyte isActive)
        {
            dbContext.Users.Load();

            if ((from user in dbContext.Users.Where(x => x.Username == username) select user.Username).Count() > 0)
            {
                return Conflict(new { message = "Username already exists. Please choose a different one." });
            }
            
            User addedUser = new User();

            addedUser.Username = username;
            addedUser.Password = password;
            addedUser.Name = name;
            addedUser.IsAdmin = isAdmin;
            addedUser.IsActive = isActive;

            dbContext.Users.Add(addedUser);
            await dbContext.SaveChangesAsync();
            return Ok(addedUser);
        }
    }
}
