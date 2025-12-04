using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/tables")]
    public class TablesController : BaseApiController<Table>
    {
        public TablesController(IGenericRepository<Table, int> repository) : base(repository)
        {
        }

        protected override bool UseSoftDelete => true;
    }
}
