using CinemaTecikets.Api.Models;

namespace CinemaTecikets.Api.Reposatory.IRepository
{
    public interface IActorImgRapositoy :IRepository<Actor>
    {
        public void RemoveRange(IEnumerable<Actor> actors);
    }
}
