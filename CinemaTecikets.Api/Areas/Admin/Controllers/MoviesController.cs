using CinemaTecikets.Api.Models;
using CinemaTecikets.Api.ViewModel;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading;

namespace CinemaTecikets.Api.Areas.Admin.Contoroller
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll},{Sd.EmployeeRoll}")]
    public class MoviesController : ControllerBase
    {
        public IUnitOfWork UnitOfWork { get; }
        public IMovieService MovieService { get; }
        public MoviesController(IUnitOfWork unitOfWork, IMovieService movieService)
        {
            UnitOfWork = unitOfWork;
            MovieService = movieService;
        }
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var movies = await UnitOfWork.MovieReposatory.GetAsync(null,
                [indexer => indexer.Category, i => i.Cinema],
                cancellationToken,
                false);

            return Ok(movies);
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToke)
        {
            var movie = await UnitOfWork.MovieReposatory.GetOneAsync(c => c.Id == id, null, cancellationToke);
            if (movie == null)
                return NotFound();


            return Ok(new 
            {
                Movie = movie,
                Actors = await UnitOfWork.ActorImgRapositoy.GetAsync(a => a.MovieId == id, null, cancellationToke),
                SupImgs = await UnitOfWork.SupImgRapositoy.GetAsync(a => a.MovieId == id, null, cancellationToke)

            });
        }
        [HttpPost("Create")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        public async Task<IActionResult> Create(CreateMoviesRequest createMoviesRequest ,CancellationToken cancellationToken)
        {
            //main Img

            var minIimg = await MovieService.SaveMainImageAsync(createMoviesRequest, cancellationToken);
            if (minIimg is null)
                return NotFound();
           var movie= createMoviesRequest.Adapt<Movie>();
            movie.MainImg = minIimg;

            //var movie = new Movie()
            //{
            //    Name = createMoviesRequest.Name,
            //    Title = createMoviesRequest.Title,
            //    Price = createMoviesRequest.Price,
            //    DateTime = DateTime.UtcNow,
            //    CinemaId=createMoviesRequest.CinemaId,
            //    MainImg=minIimg,
            //    Status = createMoviesRequest.Status,
            //    CategoryId=createMoviesRequest.CategoryId,
            //};

            var movieCreated = await UnitOfWork.MovieReposatory.CreateAsync(movie, cancellationToken);
            await UnitOfWork.MovieReposatory.CommitAsync();

            //supImg
            await MovieService.SaveSupImgAsync(createMoviesRequest, cancellationToken, movieCreated);
            //Actor
            await MovieService.SaveActorImgAsync(createMoviesRequest, cancellationToken, movieCreated);

            return CreatedAtAction(nameof(Get),new
            {
                Success="Created Movie Successfull"
            });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        public async Task<IActionResult> Edit(int id, UpdateMoviesRequest updateMoviesRequest, CancellationToken cancellationToken)
        {
            var EditMovie = await UnitOfWork.MovieReposatory.GetOneAsync(c => c.Id == id, null, cancellationToken, true);
            if (EditMovie == null)
                return NotFound();
            //min Img
             var namemainImd=await MovieService.EditMainImgAsync(updateMoviesRequest, cancellationToken, EditMovie);
            //SupImg
            await MovieService.EditSupImgAsync(updateMoviesRequest, cancellationToken,EditMovie);
            //Actor
            await MovieService.EditActorAsync(updateMoviesRequest, cancellationToken, EditMovie);

            var movie = updateMoviesRequest.Adapt<Movie>();

                movie.MainImg = namemainImd!;

            UnitOfWork.MovieReposatory.Update(movie);
            await UnitOfWork.CommitAsync();
            return NoContent();
        }

        [ActionName("Delete")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {
            var movie = await UnitOfWork.MovieReposatory.GetOneAsync(c => c.Id == id,
                [m => m.Category, m => m.Cinema],
                cancellationToken);

            if (movie == null)
                return NotFound();


            MovieService.DeleteMainImg(movie);

            MovieService.DeleteSupImg(movie);

            MovieService.DeleteActor(movie);


            UnitOfWork.MovieReposatory.Remove(movie);
            await UnitOfWork.CommitAsync();

            return RedirectToAction("Index");
        }
    }
}
