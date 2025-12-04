using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/unitMeasures")]
    public class UnitMeasureController : BaseApiController<UnitMeasure>
    {
        public UnitMeasureController(IGenericRepository<UnitMeasure, int> repository) : base(repository)
        {
        }
    }
}
