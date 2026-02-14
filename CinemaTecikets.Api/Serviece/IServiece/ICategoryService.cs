using CinemaTecikets.Api.Models;

namespace CinemaTecikets.Api.Serviece.IServiece
{
    public interface ICategoryService
    {
        Task<Cinema?> SaveMainImgAsync(CinemaCreateRequest cinemaCreateRequest, CancellationToken cancellationToken);
        Task<string?> EditMainImgAsync(Cinema oldCinema, UpdateCinemaRequest updateCinemaRequest, CancellationToken cancellationToken);
        string? Delete(Cinema cinema);
    }
}
