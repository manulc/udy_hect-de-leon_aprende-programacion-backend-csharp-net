using _02_api_rest_backend.DTOs;
using _02_api_rest_backend.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace _02_api_rest_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PostController : ControllerBase
    {
        private readonly IPostService _postService;

        // Inyección de Dependencias usando el constructor.
        public PostController(IPostService postService)
        {
            _postService = postService;
        }

        // Task es una entidad de C# que representa una tarea asíncrona.
        // NOTA1: Cuando la implementación de un método solo está formada por una sola sentencia, podemos realizar la implementación usando la flecha "=>".
        [HttpGet]
        public Task<IEnumerable<PostDTO>> GetAll() => _postService.GetAll();

        // Otra opción válida.
        // NOTA2: Siempre que usemos "await" en un método, ese método tiene que estar declarado con "async".
        /*[HttpGet]
        public async Task<IEnumerable<PostDTO>> GetAll() => await _postService.GetAll();*/
    }
}
