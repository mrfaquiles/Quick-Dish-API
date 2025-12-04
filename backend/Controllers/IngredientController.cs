using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{

    [ApiController]
    [Route("api/ingredients")]
    public class IngredientController : BaseApiController<Ingredient>
    {
        public IngredientController(IGenericRepository<Ingredient, int> repository) : base(repository) { }

        protected override string[] IncludeRelations => new[] 
        { 
            "Supplier", 
            "UnitMeasure" 
        };

        protected override bool UseSoftDelete => true;

        protected override void BeforeUpdate(Ingredient existing, Ingredient updated)
        {
            if (updated.MinQuantity > updated.Quantity)
            {
                throw new InvalidOperationException("Minimum quantity cannot be greater than current quantity.");
            }
        }

        protected override IQueryable<Ingredient> ApplyFilters(IQueryable<Ingredient> query)
        {
            return query;
        }
    }
}
