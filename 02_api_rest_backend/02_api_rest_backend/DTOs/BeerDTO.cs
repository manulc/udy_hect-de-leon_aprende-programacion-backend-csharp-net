namespace _02_api_rest_backend.DTOs
{
    public class BeerDTO
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int BrandId { get; set; }
        public decimal Alcohol { get; set; }
    }
}
