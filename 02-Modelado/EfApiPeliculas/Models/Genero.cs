using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EfApiPeliculas.Models
{
    //Para definir el nombre de la tabla y el esquema
    //[Table("TablaGeneros",Schema = "peliculas")]
    public class Genero
    {
        //[Key] para identificar la llave primaria, no es necesario si la propiedad se llama Id o <NombreClase>Id
        public int Identificador { get; set; }

        //Para establecer la longitud máxima de una cadena
        //[StringLength(150)]
        //[MaxLength(150)]

        //Para que no sea nulo
        //[Required]

        //Para cambiar el nombre de la columna en la base de datos
        //[Column("NombreGenero")]
        public string Nombre { get; set; } = null!;

        //Para establecer una relación de muchos a muchos con la entidad Pelicula, de forma Automatica
        public HashSet<Pelicula> Peliculas { get; set; }
    }
}
