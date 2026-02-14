using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Threading;

namespace CinemaTecikets.Api.Areas.Admin.Contoroller
{
    [Area("Admin")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize(Roles =$"{Sd.AdminRoll},{Sd.SuperAdminRoll},{Sd.EmployeeRoll}")]
    public class CategoriesController : ControllerBase
    {
        public IUnitOfWork UnitOfWork { get; }
        public IStringLocalizer<LocalizationController> _StringLocalizer { get; }

        public CategoriesController(IUnitOfWork unitOfWork, IStringLocalizer<LocalizationController> stringLocalizer)
        {
            UnitOfWork = unitOfWork;
            _StringLocalizer = stringLocalizer;
        }
        [HttpGet]
        public async Task<IActionResult> Get(CancellationToken cancellationToken)
        {
            var allCategories = await UnitOfWork.CategoryReposatory.GetAsync(null, null, cancellationToken, false);
            return Ok(allCategories.AsEnumerable());
        }
       
        [HttpPost("Create")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        public async Task<IActionResult> Create(CategoryRequest categoryRequest, CancellationToken cancellationToken)
        {

            var category=new Category() 
            { 
            Name= categoryRequest.Name,
            Description= categoryRequest.Description,
            };

            await UnitOfWork.CategoryReposatory.CreateAsync(category, cancellationToken);
            await UnitOfWork.CategoryReposatory.CommitAsync(); 
            return Ok( new
            {
                Success = _StringLocalizer["Category Created Succssefull"].Value
            });
        }
        [HttpGet("{id}")]
        public async Task<IActionResult> GetOne(int id, CancellationToken cancellationToken)
        {

            var categoruy = await UnitOfWork.CategoryReposatory.GetOneAsync(c => c.Id == id, null, cancellationToken);

            if (categoruy == null)
                return NotFound();

            return Ok(categoruy);
        }
        [HttpPut("{id}")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        public async Task<IActionResult> Edit(int id,EditCategoryRequest editCategoryRequest,CancellationToken cancellationToken)
        {
            var categoryInDB = await UnitOfWork.CategoryReposatory.GetOneAsync(c => c.Id == id, null, cancellationToken);

            if (categoryInDB == null)
                return NotFound();
            categoryInDB.Name= editCategoryRequest.Name;
            categoryInDB.Description= editCategoryRequest.Description;

            UnitOfWork.CategoryReposatory.Update(categoryInDB);
            await UnitOfWork.CategoryReposatory.CommitAsync();
            return Ok(new
            {
                Success = "Update Category Success"
            });
        }
        [ActionName("Delete")]
        [Authorize(Roles = $"{Sd.SuperAdminRoll},{Sd.AdminRoll}")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken cancellationToken)
        {

            var category = await UnitOfWork.CategoryReposatory.GetOneAsync(c => c.Id == id, null, cancellationToken);
            if (category == null)
                return NotFound();


            UnitOfWork.CategoryReposatory.Remove(category);
            await UnitOfWork.CategoryReposatory.CommitAsync();
            return Ok(new
            {
                Success = "Delete Category Success"
            });
        }


    }
}
