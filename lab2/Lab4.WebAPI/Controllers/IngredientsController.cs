using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Lab4.WebAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab4.WebAPI.Controllers;

[Route("api/Recipes/{recipeId}/Ingredients")]
[ApiController]
public class IngredientsController : ControllerBase
{
    private readonly IIngredientRepository _repo;

    public IngredientsController(IIngredientRepository repo)
    {
        _repo = repo;
    }

    [HttpPut("{ingredientId}")]
    public IActionResult UpdateIngredient(int recipeId, int ingredientId, IngredientUpdateDto dto)
    {
        var ingredient = new Ingredient
        {
            Id = ingredientId,
            Name = dto.Name,
            Quantity = dto.Quantity,
            Unit = dto.Unit
        };

        return _repo.Update(recipeId, ingredient) ? NoContent() : NotFound();
    }

    [HttpDelete("{ingredientId}")]
    public IActionResult DeleteIngredient(int recipeId, int ingredientId)
    {
        return _repo.Delete(recipeId, ingredientId) ? NoContent() : NotFound();
    }
}
