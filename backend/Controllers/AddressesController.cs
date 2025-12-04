using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/addresses")]
    public class AddressesController : BaseApiController<Address, long>
    {
        public AddressesController(IGenericRepository<Address, long> repository) : base(repository) { }

        protected override bool UseSoftDelete => true;
        protected override string[] IncludeRelations => new[] { "User" };

        protected override IQueryable<Address> ApplyFilters(IQueryable<Address> query)
        {
            if (HttpContext.Request.Query.TryGetValue("user_id", out var value) &&
                long.TryParse(value.FirstOrDefault(), out var userId))
            {
                query = query.Where(a => a.UserId == userId);
            }

            return query;
        }
    }
}
