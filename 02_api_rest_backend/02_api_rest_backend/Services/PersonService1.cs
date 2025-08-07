using _02_api_rest_backend.Controllers;

namespace _02_api_rest_backend.Services
{
    public class PersonService1 : IPersonService
    {
        bool IPersonService.IsValid(Person person) =>
            !(string.IsNullOrEmpty(person.Name) || person.Name.Length > 100);
    }
}
