namespace _02_api_rest_backend.DTOs
{
    public class PostDTO
    {
        public int Id { get; set; }
        public int UserId { get; set; }

        // string? -> Puede admitir el valor nulo.
        // string -> No admite el valor nulo.
        public string? Title { get; set; }

        public string? Body { get; set; }
    }
}
