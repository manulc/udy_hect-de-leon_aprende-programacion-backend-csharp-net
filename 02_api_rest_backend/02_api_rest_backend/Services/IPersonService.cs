using _02_api_rest_backend.Controllers;

namespace _02_api_rest_backend.Services
{
    public interface IPersonService
    {
        bool IsValid(Person person);
    }
}
