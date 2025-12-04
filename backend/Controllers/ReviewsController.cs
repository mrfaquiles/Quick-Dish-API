using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/reviews")]
    public class ReviewsController : BaseApiController<Review, long>
    {
        public ReviewsController(IGenericRepository<Review, long> repository) : base(repository)
        {
        }

        protected override bool UseSoftDelete => true;
        protected override string[] IncludeRelations => new[] { "User" };

        protected override void BeforeCreate(Review entity)
        {
            entity.Status ??= true;
        }
    }
}
