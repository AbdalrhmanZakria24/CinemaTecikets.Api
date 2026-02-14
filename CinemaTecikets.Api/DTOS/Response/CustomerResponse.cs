namespace CinemaTecikets.Api.DTOS.Response
{
    public class CustomerResponse
    {
        public IEnumerable<Movie>? movies { get; set; }
        public IEnumerable<MoviesSupImg>? supImgs { get; set; }
        public IEnumerable<Actor>? Actors { get; set; }
    }
}
