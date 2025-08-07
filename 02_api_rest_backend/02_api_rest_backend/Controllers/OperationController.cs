using Microsoft.AspNetCore.Mvc;

namespace _02_api_rest_backend.Controllers
{
    // [controller] = Nombre de la clase sin el sufijo "Controller", es decir, en este caso "Operation".
    [Route("api/[controller]")]
    [ApiController]
    public class OperationController : ControllerBase
    {
        // Ejemplo del endpoint -> Get "/api/operation?a=1&b=3"
        [HttpGet]
        public decimal Add(decimal a, decimal b)
        {
            return a + b;
        }

        // Ejemplo del endpoint -> Post "/api/operation"
        // Nota1: Los datos que viajan en el cuerpo o body de la petición http de tipo Post, se deserializan automáticamente en un objeto de la clase Numbers.
        // Nota2: [FromBody] es opcional.
        // Nota3: [FromHeader] para obtener cabeceras de la petición http que nos llega. Si el nombre del parámetro de entrada es distinto al nombre de la cabecera que queremos obtener,
        // tenemos que indicar el nombre de la cabecera en el atributo "Name" de [FromHeader]. En caso contrario, es opcional indicar dicho atributo.
        // Nota4: La cabecera "Host" nos dice el host desde donde se realizó la petición http y la cabecera "Content-Length" nos dice la longitud del contenido de la petición http.
        [HttpPost]
        public decimal Sub([FromBody] Numbers numbers, [FromHeader] string host, [FromHeader(Name = "Content-Length")] string contentLength)
        {
            Console.WriteLine(host);
            Console.WriteLine(contentLength);
            return numbers.Num1 - numbers.Num2;
        }

        // Ejemplo del endpoint -> Put "/api/operation?a=1&b=3"
        [HttpPut]
        public decimal Mult(decimal a, decimal b)
        {
            return a * b;
        }

        // Ejemplo del endpoint -> Delete "/api/operation?a=1&b=3"
        [HttpDelete]
        public decimal Div(decimal a, decimal b)
        {
            return a / b;
        }
    }

    public class Numbers
    {
        public int Num1 { get; set; }
        public int Num2 { get; set; }
    }
}
