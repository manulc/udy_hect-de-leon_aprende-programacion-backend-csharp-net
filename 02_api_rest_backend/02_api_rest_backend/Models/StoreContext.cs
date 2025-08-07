using Microsoft.EntityFrameworkCore;

namespace _02_api_rest_backend.Models
{
    // Clase para el contexto de Entity Framework.
    // Nota: Usamos StoreContext como nombre de la clase porque Store va a ser el nombre
    // de la base de datos.
    public class StoreContext : DbContext
    {
        // Inyección de Dependencias usando el constructor.
        public StoreContext(DbContextOptions<StoreContext> options) : base(options) // Invoca al constructor de la clase base o padre con las opciones recibidas.
        {
        }

        // Propiedades que representan Entidades de la base de datos.
        public DbSet<Beer> Beers { get; set; } // Usamos el nombre en plural para que también el nombre de la tabla en la base de datos esté en plural.
        public DbSet<Brand> Brands { get; set; }
    }
}
