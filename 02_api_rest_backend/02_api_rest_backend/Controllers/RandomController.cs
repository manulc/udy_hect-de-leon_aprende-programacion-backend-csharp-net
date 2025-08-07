using _02_api_rest_backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace _02_api_rest_backend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RandomController : ControllerBase
    {
        private IRandomService _randomsServiceSingleton1;
        private IRandomService _randomsServiceScoped1;
        private IRandomService _randomsServiceTransient1;

        private IRandomService _randomsServiceSingleton2;
        private IRandomService _randomsServiceScoped2;
        private IRandomService _randomsServiceTransient2;

        public RandomController(
            [FromKeyedServices("randomSingleton")] IRandomService randomServiceSingleton1,
            [FromKeyedServices("randomScoped")] IRandomService randomServiceScoped1,
            [FromKeyedServices("randomTransient")] IRandomService randomServiceTransient1,
            [FromKeyedServices("randomSingleton")] IRandomService randomServiceSingleton2,
            [FromKeyedServices("randomScoped")] IRandomService randomServiceScoped2,
            [FromKeyedServices("randomTransient")] IRandomService randomServiceTransient2
            )
        {
            _randomsServiceSingleton1 = randomServiceSingleton1;
            _randomsServiceScoped1 = randomServiceScoped1;
            _randomsServiceTransient1 = randomServiceTransient1;
            _randomsServiceSingleton2 = randomServiceSingleton2;
            _randomsServiceScoped2 = randomServiceScoped2;
            _randomsServiceTransient2 = randomServiceTransient2;
        }

        [HttpGet]
        public Dictionary<string, int> Get()
        {
            Dictionary<string, int> dic = new Dictionary<string, int>();

            dic.Add("Singleton 1", _randomsServiceSingleton1.Value);
            dic.Add("Scoped 1", _randomsServiceScoped1.Value);
            dic.Add("Transient 1", _randomsServiceTransient1.Value);
            dic.Add("Singleton 2", _randomsServiceSingleton2.Value);
            dic.Add("Scoped 2", _randomsServiceScoped2.Value);
            dic.Add("Transient 2", _randomsServiceTransient2.Value);

            return dic;
        }
    }
}
