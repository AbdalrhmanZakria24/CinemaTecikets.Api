
using CinemaTecikets.Api.ViewModel;

namespace CinemaTecikets.Api.Serviece.IServiece
{
    public interface IMovieService
    {
        //save
        Task<string?> SaveMainImageAsync(CreateMoviesRequest createMoviesRequest, CancellationToken cancellationToken);
        Task<string?> SaveSupImgAsync(CreateMoviesRequest createMoviesRequest, CancellationToken cancellationToken, Movie movieCreated);
        Task<string?> SaveActorImgAsync(CreateMoviesRequest createMoviesRequest, CancellationToken cancellationToken, Movie movieCreated);

        //edit
        Task<string?> EditMainImgAsync(UpdateMoviesRequest updateMoviesRequest, CancellationToken cancellationToken, Movie EditMovie);
        Task<string?> EditSupImgAsync(UpdateMoviesRequest updateMoviesRequest, CancellationToken cancellationToken, Movie EditMovie);
        Task<string?> EditActorAsync(UpdateMoviesRequest updateMoviesRequest, CancellationToken cancellationToken, Movie EditMovie);

        //delete
        string? DeleteActor(Movie movie);
        string? DeleteSupImg(Movie movie);
        string? DeleteMainImg(Movie movie);
    }
}
