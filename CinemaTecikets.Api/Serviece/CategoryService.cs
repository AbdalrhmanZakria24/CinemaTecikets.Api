using CinemaTecikets.Api.Models;
using CinemaTecikets.Api.Serviece.IServiece;
using CinemaTecikets.Api.UnitOfWork;
using Mapster;
using System.Threading.Tasks;

namespace CinemaTecikets.Api.Serviece
{
    public class CategoryService: ICategoryService
    {
        public CategoryService(IUnitOfWork unitOfWork)
        {
            UnitOfWork = unitOfWork;
        }

        public IUnitOfWork UnitOfWork { get; }

        //save

        public  async Task<Cinema?> SaveMainImgAsync(CinemaCreateRequest cinemaCreateRequest, CancellationToken cancellationToken)
        {
            var cinema=cinemaCreateRequest.Adapt<Cinema>();
            if (cinemaCreateRequest.Img is not null && cinemaCreateRequest.Img.Length > 0)
            {
                var ImgName = Guid.NewGuid().ToString() + Path.GetExtension(cinemaCreateRequest.Img.FileName);
                var ImgPath = Path.Combine(Directory.GetCurrentDirectory()
                    , "wwwroot/assets/img/cinemaImg", ImgName);
                //if (!System.IO.File.Exists(ImgPath))
                //{
                //    System.IO.File.Create(ImgPath);
                //}
                using (var system = System.IO.File.Create(ImgPath))
                {
                   await cinemaCreateRequest.Img.CopyToAsync(system);
                }
                cinema.Img = ImgName;
            }
            await UnitOfWork.CinemaReposatory.CreateAsync(cinema, cancellationToken);
            await UnitOfWork.CinemaReposatory.CommitAsync();
            return cinema;
        }

        //edit
       public async Task<string?> EditMainImgAsync(Cinema oldCinema,UpdateCinemaRequest updateCinemaRequest, CancellationToken cancellationToken)
        {
            if (updateCinemaRequest.Img != null && updateCinemaRequest.Img.Length > 0)
            {

                if (!string.IsNullOrEmpty(oldCinema.Img))
                {
                    var oldPath = Path.Combine(Directory.GetCurrentDirectory(),
                        "wwwroot/assets/img/cinemaImg", oldCinema.Img);
                    if (System.IO.File.Exists(oldPath))
                        System.IO.File.Delete(oldPath);
                }


                var imgName = Guid.NewGuid() + Path.GetExtension(updateCinemaRequest.Img.FileName);
                var imgPath = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot/assets/img/cinemaImg", imgName);

                using (var stream = System.IO.File.Create(imgPath))
                {
                   await updateCinemaRequest.Img.CopyToAsync(stream);
                }

                oldCinema.Img = imgName;
            }
            return "Img Edit";
        }

        //Delete
        public string? Delete(Cinema cinema)
        {
            if (!string.IsNullOrEmpty(cinema.Img))
            {
                var oldImgPath = Path.Combine(Directory.GetCurrentDirectory(),
                    "wwwroot/assets/img/cinemaImg", cinema.Img);

                if (System.IO.File.Exists(oldImgPath))
                {
                    System.IO.File.Delete(oldImgPath);
                }
            }
            return "deleted sucssec";
        }

    }
}
