using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/suppliers")]
    public class SuppliersController : BaseApiController<Supplier>
    {
        public SuppliersController(IGenericRepository<Supplier, int> repository) : base(repository)
        {
        }
    }
}
