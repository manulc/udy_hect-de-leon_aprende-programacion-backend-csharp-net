using _02_api_rest_backend.Controllers;

namespace _02_api_rest_backend.Services
{
    public class PersonService2 : IPersonService
    {
        bool IPersonService.IsValid(Person person) =>
            !string.IsNullOrEmpty(person.Name) && (person.Name.Length > 3 && person.Name.Length <= 100);
    }
}
