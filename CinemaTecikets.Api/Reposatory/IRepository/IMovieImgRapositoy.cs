using CinemaTecikets.Api.Models;

namespace CinemaTecikets.Api.Reposatory.IRepository
{
    public interface IMovieImgRapositoy : IRepository<MoviesSupImg>
    {
        public void RemoveRange(IEnumerable<MoviesSupImg> moviesImgs);
    }
}
