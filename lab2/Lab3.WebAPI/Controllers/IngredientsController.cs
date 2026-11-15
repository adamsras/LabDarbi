using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;

namespace Lab3.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class IngredientsController : ControllerBase
{
    private readonly RecipeDbContext _db;

    public IngredientsController()
    {
        _db = new RecipeDbContext();
    }

    [HttpGet("{id}")]
    public Ingredient? GetIngredient(int id)
    {
        return _db.Ingredients.FirstOrDefault(i => i.Id == id);
    }

    // 1 receptes sast.
    [HttpGet("recipe/{recipeId}")]
    public Ingredient[] GetRecipeIngredients(int recipeId)
    {
        return _db.Ingredients.Where(i => i.RecipeId == recipeId).ToArray();
    }

    [HttpPost]
    public IActionResult Post([FromBody] Ingredient ingredient)
    {
        if (!_db.Recipes.Any(r => r.Id == ingredient.RecipeId))
            return BadRequest("Recipe not found");

        _db.Ingredients.Add(ingredient);
        _db.SaveChanges();
        return Ok(ingredient);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateIngredient(int id, [FromBody] Ingredient ingredient)
    {
        var existing = _db.Ingredients.FirstOrDefault(i => i.Id == id);
        if (existing == null)
            return NotFound();
        if (!_db.Recipes.Any(r => r.Id == ingredient.RecipeId))
            return BadRequest("Recipe not found");

        existing.Name = ingredient.Name;
        existing.Quantity = ingredient.Quantity;
        existing.Unit = ingredient.Unit;
        existing.RecipeId = ingredient.RecipeId;
        _db.SaveChanges();
        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public void DeleteIngredient(int id)
    {
        var ingredient = _db.Ingredients.FirstOrDefault(i => i.Id == id);
        if (ingredient != null)
        {
            _db.Ingredients.Remove(ingredient);
            _db.SaveChanges();
        }
    }

    // 10
    [HttpGet("search")]
    public Ingredient[] Search(string? name, string? unit)
    {
        var q = _db.Ingredients.AsQueryable();
        if (!string.IsNullOrEmpty(name))
            q = q.Where(i => i.Name.Contains(name));
        if (!string.IsNullOrEmpty(unit))
            q = q.Where(i => i.Unit == unit);
        return q.ToArray();
    }
}
