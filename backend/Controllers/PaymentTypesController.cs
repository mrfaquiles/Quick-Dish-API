using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/paymentTypes")]
    public class PaymentTypesController : BaseApiController<PaymentType>
    {
        public PaymentTypesController(IGenericRepository<PaymentType, int> repository) : base(repository)
        {
        }

        protected override bool UseSoftDelete => true;
    }
}
