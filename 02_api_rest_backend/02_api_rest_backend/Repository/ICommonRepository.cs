namespace _02_api_rest_backend.Repository
{
    public interface ICommonRepository<TEntity>
    {
        Task<List<TEntity>> GetAllAsync();
        List<TEntity> GetAll();
        Task<TEntity?> GetByIdAsync(int id);
        TEntity? GetById(int id);
        Task SaveAsync(TEntity entity);
        void Save(TEntity entity);
        Task DeleteAsync(TEntity entity);
        void Delete(TEntity entity);
        IEnumerable<TEntity> Search(Func<TEntity, bool> filter);

    }
}
