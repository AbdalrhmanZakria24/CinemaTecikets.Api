using CinemaTecikets.Api.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTecikets.Api.Areas.Customer.Controllers
{
    [Area("Customer")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
        public IUnitOfWork _UnitOfWork { get; }
        public ValuesController(IUnitOfWork unitOfWork)
        {
            _UnitOfWork = unitOfWork;
        }

        [HttpGet("Get")]
        public async Task<IActionResult> Get()
        {
            var movies = await _UnitOfWork.MovieReposatory.GetAsync();
            var SupImg = await _UnitOfWork.SupImgRapositoy.GetAsync();
            var ActorsImg = await _UnitOfWork.ActorImgRapositoy.GetAsync();

            return Ok(new CustomerResponse()
            {
                movies = movies,
                Actors = ActorsImg,
                supImgs = SupImg
            });

        }
        [HttpGet("Item/{id}")]
        public async Task<IActionResult> Item(int id, CancellationToken cancellationToken)
        {
            var movie = await _UnitOfWork.MovieReposatory.GetOneAsync(m => m.Id == id, include: new Expression<Func<Movie, object>>[]
        {
            m => m.SupImgs,
            m => m.Actors,
            m => m.Category,
            m => m.Cinema
        }, cancellationToken: cancellationToken);
            if (movie == null)

                return NotFound();


            return Ok(new 
            {
                Movie= movie
            });

        }
    }
}
