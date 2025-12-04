using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/deliveries")]
    public class DeliveriesController : BaseApiController<Delivery, long>
    {
        public DeliveriesController(IGenericRepository<Delivery, long> repository) : base(repository) { }

        protected override bool UseSoftDelete => true;
        protected override string[] IncludeRelations => new[] { "Address" };
    }
}
