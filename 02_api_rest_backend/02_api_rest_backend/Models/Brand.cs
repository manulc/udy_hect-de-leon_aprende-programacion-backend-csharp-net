using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace _02_api_rest_backend.Models
{
    // Modelo que representa una tabla de la base de datos.
    public class Brand
    {
        [Key] // Indicamos cual es la propiedad que representa la clave primaria.
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Para generar automáticamente los valores de esta clave primaria de forma incremental.
        public int BrandID { get; set; }

        public string? Name { get; set; }
    }
}
