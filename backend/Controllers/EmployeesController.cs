using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/employees")]
    public class EmployeesController : BaseApiController<Employee>
    {
        public EmployeesController(IGenericRepository<Employee, int> repository) : base(repository)
        {
        }

        protected override bool UseSoftDelete => true;

        protected override string[] IncludeRelations => new[]
        {
            "User"
        };
    }
}
