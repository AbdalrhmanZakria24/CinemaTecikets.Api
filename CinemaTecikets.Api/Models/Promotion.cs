namespace CinemaTecikets.Api.Models
{
    public class Promotion
    {
        public int Id { get; set; }
        public string Code { get; set; }
        public bool Isvalid { get; set; }
        public DateTime ValidTo { get; set; }
        public int MaxUsing { get; set; }
        public decimal Descount { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }
    }
}
