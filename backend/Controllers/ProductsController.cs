using Microsoft.AspNetCore.Mvc;
using Quick_Dish.Domain.Interfaces;
using Quick_Dish.Models;

namespace Quick_Dish.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : BaseApiController<Product>
    {
        public ProductsController(IGenericRepository<Product, int> repository) : base(repository) { }

        protected override string[] IncludeRelations => new[]
        {
            "Category",
            "ProductIngredients.Ingredient"
        };

        protected override bool UseSoftDelete => true;

        protected override void BeforeCreate(Product entity)
        {
            if (!string.IsNullOrWhiteSpace(entity.ImageBase64))
                entity.ImagePath = entity.ImageBase64;

            // Ensure status is not null for DB constraints.
            entity.Status ??= true;
        }

        protected override void BeforeUpdate(Product existing, Product updated)
        {
            if (!string.IsNullOrWhiteSpace(updated.ImageBase64))
            {
                existing.ImagePath = updated.ImageBase64;
            }
            else
            {
                updated.ImagePath = existing.ImagePath;
            }

            // Preserve or default status when not provided by the client.
            updated.Status ??= existing.Status ?? true;
        }
    }
}
