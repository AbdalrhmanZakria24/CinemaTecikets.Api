namespace CinemaTecikets.Api.DTOS.Request
{
    public class CategoryRequest
    {
        public int Id { get; set; }
        public string Name { get; set; }=string.Empty;
        public string? Description { get; set; }
        public bool? Status { get; set; }
    }
}
