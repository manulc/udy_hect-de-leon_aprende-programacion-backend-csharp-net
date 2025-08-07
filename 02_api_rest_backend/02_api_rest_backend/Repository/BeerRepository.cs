using _02_api_rest_backend.Models;
using Microsoft.EntityFrameworkCore;

namespace _02_api_rest_backend.Repository
{
    public class BeerRepository : ICommonRepository<Beer>
    {
        private readonly StoreContext _storeContext; // Conexto de Entity Framework (EF).

        // Inyección de Dependencias usando el constructor.
        public BeerRepository(StoreContext storeContext)
        {
            _storeContext = storeContext;
        }

        public Task<List<Beer>> GetAllAsync() => _storeContext.Beers.ToListAsync();

        public List<Beer> GetAll() => _storeContext.Beers.ToList();

        public Task<Beer?> GetByIdAsync(int id) => _storeContext.Beers.FindAsync(id).AsTask();

        public Beer? GetById(int id) => _storeContext.Beers.Find(id);

        public async Task SaveAsync(Beer beer)
        {
            // Si no tiene ID, significa que se trata de una nueva inserción en la base de datos.
            if (beer.BeerID == 0)
            {
                // Añade la nueva cerveza al contexto de la base de datos pero esta operación no realiza los cambios en la base de datos.
                await _storeContext.Beers.AddAsync(beer);
            }

            // En este punto se hace realiza el commit en la base de datos y, por lo tanto, se aplican los cambios.
            await _storeContext.SaveChangesAsync();
        }

        public void Save(Beer beer)
        {
            // Si no tiene ID, significa que se trata de una nueva inserción en la base de datos.
            if (beer.BeerID == 0)
            {
                // Añade la nueva cerveza al contexto de la base de datos pero esta operación no realiza los cambios en la base de datos.
                _storeContext.Beers.Add(beer);
            }

            // En este punto se hace realiza el commit en la base de datos y, por lo tanto, se aplican los cambios.
            _storeContext.SaveChanges();
        }

        public async Task DeleteAsync(Beer beer)
        {
            // Elimina la cerveza de la lista pero esta operación no realiza los cambios en la base de datos.
            _storeContext.Beers.Remove(beer);

            // En este punto se hace realiza el commit en la base de datos y, por lo tanto, se aplican los cambios.
            await _storeContext.SaveChangesAsync();
        }

        public void Delete(Beer beer)
        {
            // Elimina la cerveza de la lista pero esta operación no realiza los cambios en la base de datos.
            _storeContext.Beers.Remove(beer);

            // En este punto se hace realiza el commit en la base de datos y, por lo tanto, se aplican los cambios.
            _storeContext.SaveChanges();
        }

        // Función de Orden Superior.
        // Busqueda genérica por predicado.
        public IEnumerable<Beer> Search(Func<Beer, bool> filter) =>
            _storeContext.Beers.Where(filter);

        

        

        /*public Task Save(Beer entity)
        {
            throw new NotImplementedException();
        }*/

        public void Update(Beer entity)
        {
            throw new NotImplementedException();
        }
    }
}
