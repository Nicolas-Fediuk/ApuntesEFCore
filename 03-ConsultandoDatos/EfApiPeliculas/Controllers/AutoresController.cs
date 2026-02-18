using EfApiPeliculas.DTOs;
using EfApiPeliculas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EfApiPeliculas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AutoresController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public AutoresController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ActorDTO>>> Get()
        {
            var actores = await _context.Actores.Select(x => new ActorDTO {Id = x.Id, Nombre = x.Nombre }).ToListAsync();
            return Ok(actores);
        }

    }
}
