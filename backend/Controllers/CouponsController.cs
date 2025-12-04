using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/coupons")]
    public class CouponsController : BaseApiController<Coupon>
    {
        public CouponsController(IGenericRepository<Coupon, int> repository) : base(repository)
        {
        }

        protected override bool UseSoftDelete => true;

        protected override string[] IncludeRelations => new[]
        {
            "Payments"
        };
    }
}
