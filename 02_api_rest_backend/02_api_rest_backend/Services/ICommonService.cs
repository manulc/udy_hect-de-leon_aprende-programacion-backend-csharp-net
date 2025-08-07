namespace _02_api_rest_backend.Services
{
    // Usamos genéricos para construir un servicio genérico y no únicamente válido para el elemento Beer.
    public interface ICommonService<T, TR>
    {
        Task<IEnumerable<T>> GetAllAsync();
        IEnumerable<T> GetAll();
        Task<T?> GetByIdAsync(int id);
        T? GetById(int id);
        Task<T> SaveAsync(TR requestDTO);
        T Save(TR requestDTO);
        Task<T?> UpdateByIdAsync(int id, TR requestDTO);
        T? UpdateById(int id, TR requestDTO);
        Task<bool> DeleteByIdAsync(int id);
        bool DeleteById(int id);
        List<string> Validate(TR requestDTO, int id);

    }
}
