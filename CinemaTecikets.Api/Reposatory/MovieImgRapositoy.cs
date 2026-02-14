

namespace CinemaTecikets.Api.Reposatory
{
    public class MovieImgRapositoy : Repository<MoviesSupImg>,IMovieImgRapositoy
    {
        private ApplicationDbContext _context;
        public MovieImgRapositoy(ApplicationDbContext context):base(context) 
        {
            _context = context;
        }
        public void RemoveRange(IEnumerable<MoviesSupImg> moviesImgs)
        {
            _context.RemoveRange(moviesImgs);
        }
    }
}
