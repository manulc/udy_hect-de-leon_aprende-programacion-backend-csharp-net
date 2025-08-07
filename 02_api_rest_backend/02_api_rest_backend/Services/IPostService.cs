using _02_api_rest_backend.DTOs;

namespace _02_api_rest_backend.Services
{
    public interface IPostService
    {
        Task<IEnumerable<PostDTO>> GetAll();
    }
}
