using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    public class CategoriesController : BaseApiController<Category>
    {
        public CategoriesController(DemoDbContext context) : base(context)
        {
        }

        public override async Task<ActionResult<Category>> PostItem(Category item)
        {
            var now = DateTime.UtcNow;
            item.CreatedAt = now;
            item.UpdatedAt = now;

            if (item.Status == false)
            {
                item.Status = true;
            }

            return await base.PostItem(item);
        }

        public override async Task<IActionResult> PutItem(int id, Category item)
        {
            item.UpdatedAt = DateTime.UtcNow;

            return await base.PutItem(id, item);
        }
    }
}