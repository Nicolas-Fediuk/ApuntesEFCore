using EfApiPeliculas.DTOs;
using EfApiPeliculas.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EfApiPeliculas.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CinesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public CinesController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CineDTO>>> Get()
        {
            return await _context.Cines.Select(x => new CineDTO{ 
                Id = x.Id,
                Nombre = x.Nombre,
                Latitud = x.Ubicacion.Y,
                longitud = x.Ubicacion.X
            }).ToListAsync();
        }

        [HttpGet("CinesCercanos")]
        // Para obtener los cines más cercanos a una ubicación dada, se puede usar la función de distancia geográfica proporcionada por NetTopologySuite. En este ejemplo, se asume que las coordenadas de longitud y latitud se reciben como parámetros en la consulta.
        public async Task<ActionResult> Get(double longitud, double latitud)
        {
            // Para calcular la distancia entre dos puntos geográficos, se puede usar la fórmula de Haversine o una biblioteca de geometría como NetTopologySuite.
            var geometryFactory = NetTopologySuite.NtsGeometryServices.Instance.CreateGeometryFactory(srid: 4326);

            // Crear un punto geográfico a partir de las coordenadas proporcionadas
            var miUbicacion = geometryFactory.CreatePoint(new NetTopologySuite.Geometries.Coordinate(longitud, latitud));
            var distanciaMaximaEnMetros = 2000;

            var cines = await _context.Cines
                .OrderBy(x => x.Ubicacion.Distance(miUbicacion))
                //Para filtrar los cines que se encuentran dentro de una distancia máxima, se puede usar la función IsWithinDistance de NetTopologySuite, que devuelve true si la distancia entre dos geometrías es menor o igual a un valor especificado.
                .Where(x => x.Ubicacion.IsWithinDistance(miUbicacion,distanciaMaximaEnMetros))
                .Select(x => new
                {
                    Nombre = x.Nombre,
                    Distacia = Math.Round(x.Ubicacion.Distance(miUbicacion))
                }).ToListAsync();

            return Ok(cines);
        }
    }
}
