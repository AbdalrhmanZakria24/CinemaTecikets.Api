using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CinemaTecikets.Api.Areas.Admin.Contoroller
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll},{Sd.EmployeeRoll}")]
    public class CinemasController : ControllerBase
    {
        public IUnitOfWork UnitOfWork { get; }
        public ICategoryService CategoryService { get; }


        public CinemasController(IUnitOfWork unitOfWork, ICategoryService categoryService)
        {
            UnitOfWork = unitOfWork;
            CategoryService = categoryService;
        }
        [HttpGet("Get")]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var cinema = await UnitOfWork.CinemaReposatory.GetAsync(Tracked: false, cancellationToken: cancellationToken);

            return Ok(cinema.AsEnumerable());
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {

            var edit = await UnitOfWork.CinemaReposatory.GetOneAsync
                (expression: c => c.Id == id, null, cancellationToken, false);


            if (edit == null)
                return NotFound();

            return Ok(edit);
        }
        [HttpPost("Create")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        public async Task<IActionResult> Create([FromForm]CinemaCreateRequest cinemaCreateRequest, CancellationToken cancellationToken)
        {

          var cinema=  await CategoryService.SaveMainImgAsync(cinemaCreateRequest, cancellationToken);
            if (cinema is null)
                return BadRequest(new ErrorModel
                {
                    Code = "Cinema Cannot Create",
                    Description = "Cinema Cannot Create"
                });
            
            return CreatedAtAction(nameof(GetOne), new
            {
                Id = cinema.Id,
            }, new
            {
                Success = "Add Cinema Success"
            });
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Edit(int id,UpdateCinemaRequest updateCinemaRequest, CancellationToken cancellationToken)
        {

            var oldCinema = await UnitOfWork.CinemaReposatory.GetOneAsync(c => c.Id == id, null, cancellationToken);

            if (oldCinema == null)
                return NotFound();


            oldCinema.Name = updateCinemaRequest.Name;
            oldCinema.Address = updateCinemaRequest.Address;
            oldCinema.Rate = updateCinemaRequest.Rate;
            oldCinema.Status = updateCinemaRequest.Status;
            if (updateCinemaRequest.Img is not null)
                await CategoryService.EditMainImgAsync(oldCinema, updateCinemaRequest, cancellationToken);

            UnitOfWork.CinemaReposatory.Update(oldCinema);
            await UnitOfWork.CinemaReposatory.CommitAsync();
            return NoContent();
            
        }
        [HttpDelete("{id}"), ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {

            var cinema = await UnitOfWork.CinemaReposatory.GetOneAsync(c => c.Id == id, null, cancellationToken);
            if (cinema == null) return NotFound();
            CategoryService.Delete(cinema);

            UnitOfWork.CinemaReposatory.Remove(cinema);
            await UnitOfWork.CinemaReposatory.CommitAsync();
            return NoContent();
        }
    }
}
