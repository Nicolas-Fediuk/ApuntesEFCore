using EfApiPeliculas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EfApiPeliculas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GenerosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public GenerosController(ApplicationDbContext applicationDbContext)
        {
            _context = applicationDbContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Genero>>> Get()
        {
            return await _context.Generos.OrderBy(x => x.Nombre).ToListAsync();
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<Genero>> Get(int id)
        {
            var resultado = await _context.Generos.FirstOrDefaultAsync(x => x.Identificador == id);

            if (resultado is null)
            {
                return NotFound();
            }

            return resultado;
        }

        [HttpGet("primero")]
        public async Task<ActionResult<Genero>> Primero()
        {
            var resultado = await _context.Generos.FirstOrDefaultAsync(x => x.Nombre.StartsWith("Z"));

            if (resultado is null)
            {
                return NotFound();
            }

            return resultado;
        }

        [HttpGet("filtrar")]
        public async Task<ActionResult<IEnumerable<Genero>>> filtrar(string nombre)
        {
            var filtrado = await _context.Generos.Where(x => x.Nombre.Contains(nombre)).ToListAsync();

            return filtrado;
        }

        [HttpGet("paginacion")]
        public async Task<ActionResult<IEnumerable<Genero>>> paginacion(int pagina = 1)
        {
            var cantidadDeResgistrosPorPagina = 2;
            var generos = await _context.Generos
                .Skip((pagina -1 ) * cantidadDeResgistrosPorPagina)
                .Take(cantidadDeResgistrosPorPagina)
                .ToListAsync();
            return generos;
        }


    }
}
