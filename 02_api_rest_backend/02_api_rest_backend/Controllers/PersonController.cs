using _02_api_rest_backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace _02_api_rest_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;

        // Inyección de Dependencias usando el constructor.
        /*public PersonController(IPersonService personService)
        {
            _personService = personService;
        }*/

        // Inyección de Dependencias mediante clave usando el constructor.
        public PersonController([FromKeyedServices("personService1")] IPersonService personService)
        {
            _personService = personService;
        }

        // Endpoint -> Get "/api/person/all
        // Nota: Si el cuerpo de un método solo tiene una sentencia, podemos implementar dicho método usando la flecha "=>".
        [HttpGet("all")] // Concatena "all" al final del endpoint.
        public List<Person> GetPeople() => PersonRepository.Persons;

        // "StringComparison.OrdinalIgnoreCase" -> Para que no tenca en cuenta minúsculas y mayúsculas a la hora de realizar las comparaciones.
        [HttpGet("/search/{name}")]
        public List<Person> GetPeople(string name) =>
            PersonRepository.Persons.Where(person => person.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();

        // Endpoint -> Get "/api/person/{id}
        // ActionResult nos permite manjerar o considerar más de un tipo de respuesta http en un mismo método handler devolviendo datos en el cuerpo o body de la respuesta http.
        // En este caso, ActionResult<Person> indica que tenemos que devolver un dato de tipo Person en el cuerpo o body de la respuesta http.
        [HttpGet("{id}")]
        public ActionResult<Person> GetById(int id)
        {
            // FirstOrDefault -> Si no se encuentra, devuelve null.
            Person? person = PersonRepository.Persons.FirstOrDefault(person => person.Id == id);
            return person == null ? NotFound() : Ok(person);
        }

        // IActionResult, al igual que ActionResult, nos permite manjerar o considerar más de un tipo de respuesta http en un mismo método handler pero se utiliza cuando no
        // queremos devolver nada en el cuerpo o body de la respuesta http.
        // FromBody es opcional para la deserialización del cuerpo o body de la petición http en un objeto de una determinada clase.
        [HttpPost]
        public IActionResult Add([FromBody] Person person)
        {
            if (!_personService.IsValid(person))
                return BadRequest();

            PersonRepository.Persons.Add(person);

            return NoContent();
        }
    }

    public class PersonRepository
    {
        public static List<Person> Persons = new List<Person>()
        {
            new Person { Id = 1, Name = "Pedro", Birthdate = new DateTime(1980, 12, 3) },
            new Person { Id = 2, Name = "John", Birthdate = new DateTime(1992, 11, 3) },
            new Person { Id = 3, Name = "Ana", Birthdate = new DateTime(1985, 01, 08) },
            new Person { Id = 4, Name = "Hugo", Birthdate = new DateTime(1995, 01, 30) }
        };
    }

    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime Birthdate { get; set; }
    }
}
