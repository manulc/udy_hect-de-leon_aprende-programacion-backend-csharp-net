namespace _02_api_rest_backend.Services
{
    public class RandomService : IRandomService
    {
        public int Value { get; }

        public RandomService()
        {
            Value = new Random().Next(1000);
        }
    }
}
