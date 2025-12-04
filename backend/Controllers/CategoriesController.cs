using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoriesController : BaseApiController<Category>
    {
        public CategoriesController(IGenericRepository<Category, int> repository) : base(repository)
        {
        }
        protected override bool UseSoftDelete => true;

        protected override void BeforeCreate(Category entity)
        {
            if (!string.IsNullOrWhiteSpace(entity.ImageBase64))
                entity.ImagePath = entity.ImageBase64;
        }

        protected override void BeforeUpdate(Category existing, Category updated)
        {
            if (!string.IsNullOrWhiteSpace(updated.ImageBase64))
            {
                existing.ImagePath = updated.ImageBase64;
                return;
            }
            updated.ImagePath = existing.ImagePath;
        }
    }
}
