using _02_api_rest_backend.DTOs;
using System.Text.Json;

namespace _02_api_rest_backend.Services
{
    public class PostService : IPostService
    {
        private readonly HttpClient _httpClient;

        // Inyección de Dependencias usando el constructor.
        public PostService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Task es una entidad de C# que representa una tarea asíncrona.
        // NOTA: Siempre que usemos "await" en un método, ese método tiene que estar declarado con "async".
        public async Task<IEnumerable<PostDTO>> GetAll()
        {
            // Se comentan estas líneas porque ahora usamos el cliente Http que hemos configurado, como una dependencia para este servicio PostService,
            // en el archivo principal de la aplicación Program.
            //string url = "https://jsonplaceholder.typicode.com/posts";
            //HttpResponseMessage response = await _httpClient.GetAsync(url);

            HttpResponseMessage response = await _httpClient.GetAsync(_httpClient.BaseAddress);
            string bodyResponse = await response.Content.ReadAsStringAsync();

            // Para que el proceso de deserialización se haga correctamente (debido a que los nombres de las propiedades del Json obtenido están en minúscula
            // y los nombres de las propiedades de la clase PostDTO comienzan en mayúscula), ponemos la opción PropertyNameCaseInsensitive en true.
            JsonSerializerOptions options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            // Deserializamos el Json obtenido de la petición http anterior.
            // Nota: Con "!" indicamos al compilador que el dato no va a ser nulo.
            IEnumerable<PostDTO>? posts = JsonSerializer.Deserialize<IEnumerable<PostDTO>>(bodyResponse, options)!;

            return posts;
        }
    }
}
