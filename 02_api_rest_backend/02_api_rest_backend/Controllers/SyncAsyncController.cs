using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace _02_api_rest_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SyncAsyncController : ControllerBase
    {
        // Este método handler simula la ejecución síncrona de 2 tareas (una conexión a una base de datos y el envío de un email).
        [HttpGet("sync")]
        public ActionResult<TimeSpan> GetSync()
        {
            // Stopwatch funciona como un cronómetros para medir el tiempo de ejecución.
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start(); // Comienza a contar el tiempo.

            // Simulamos el tiempo de conexión a una base de datos.
            Thread.Sleep(1000); // 1000 ms -> 1 seg
            Console.WriteLine("Conexión a la base de datos terminada");

            // Simulamos el tiempo de envío de un email.
            Thread.Sleep(1000);
            Console.WriteLine("Envío de email terminado");

            Console.WriteLine("Todas las tareas han terminado");

            stopwatch.Stop(); // Termina de contar el tiempo.

            return Ok(stopwatch.Elapsed); // Nos da el tiempo medido.
        }

        // Este método handler simula la ejecución asíncrona de 2 tareas (una conexión a una base de datos y el envío de un email).
        // Task es una entidad de C# que representa una tarea asíncrona.
        // NOTA: Siempre que usemos "await" en un método, ese método tiene que estar declarado con "async".
        [HttpGet("async")]
        public async Task<ActionResult<int>> GetAsync()
        {
            // Stopwatch funciona como un cronómetros para medir el tiempo de ejecución.
            Stopwatch stopwatch = Stopwatch.StartNew();
            stopwatch.Start(); // Comienza a contar el tiempo.

            // Creamos una tarea asíncrona que simula la conexión con una base de datos.
            Task<int> task1 = new Task<int>(() =>
            {
                Thread.Sleep(1000); // 1000 ms -> 1 seg
                Console.WriteLine("Conexión a la base de datos terminada.");
                return 1;
            });

            // Creamos una tarea asíncrona que simula el envío de un email.
            Task<int> task2 = new Task<int>(() =>
            {
                Thread.Sleep(1000);
                Console.WriteLine("Envío de email terminado.");
                return 2;
            });

            // Ejecutamos o iniciamos las tareas asíncronas.
            // En este punto, no hay bloqueo de la ejecución del método, es decir, continua con la ejecución de las siguientes sentencias que haya a continuación.
            task1.Start();
            task2.Start();

            Console.WriteLine("Hago otra cosa.");

            // En este punto, la ejecución del método se bloquea hasta que las tareas asíncronas "task1" y "task2 hayan finalizado sus ejecuciones.
            // Hasta que no haya terminado la tareas asíncronas, no podemos enviar la respuesta http al cliente.
            int result1 = await task1;
            int result2 = await task2;

            Console.WriteLine("Todo ha terminado.");

            stopwatch.Stop(); // Termina de contar el tiempo.

            return Ok($"Result1: {result1}\nResult2: {result2}\nTiempo: {stopwatch.Elapsed}"); // Nos da el tiempo medido.
        }
    }
}
