using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace _02_api_rest_backend.Models
{
    // Modelo que representa una tabla de la base de datos.
    public class Beer
    {
        [Key] // Indicamos cual es la propiedad que representa la clave primaria.
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)] // Para generar automáticamente los valores de esta clave primaria de forma incremental.
        public int BeerID { get; set; }

        public string? Name { get; set; }

        // Indicamos el tipo de campo que tiene que crearse en la base de datos para esta propiedad y la máxima cantidad de dígitos en la parte entera y decimal para ese campo.
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Alcohol { get; set; }

        public int BrandID { get; set; }

        [ForeignKey("BrandID")] // Indicamos que la propiedad anterior "BrandID" es una clave foránea de la entidad Brand.
        public virtual Brand? Brand { get; set; }
    }
}
