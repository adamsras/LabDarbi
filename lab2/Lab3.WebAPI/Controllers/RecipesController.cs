using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RecipesController : ControllerBase
{
    private readonly RecipeDbContext _db;

    public RecipesController()
    {
        _db = new RecipeDbContext();
    }

    [HttpGet]
    public Recipe[] GetRecipes()
    {
        return _db.Recipes.ToArray();
    }

    [HttpGet("{id}")]
    public Recipe? GetRecipe(int id)
    {
        return _db.Recipes
            .Include(r => r.Category)
            .Include(r => r.Ingredients)
            .FirstOrDefault(r => r.Id == id);
    }

    [HttpPost]
    public void Post([FromBody] Recipe recipe)
    {
        _db.Recipes.Add(recipe);
        _db.SaveChanges();
    }

    [HttpDelete("{id}")]
    public void DeleteRecipe(int id)
    {
        var recipe = _db.Recipes.FirstOrDefault(r => r.Id == id);
        if (recipe != null)
        {
            _db.Recipes.Remove(recipe);
            _db.SaveChanges();
        }
    }

    [HttpPut("{id}")]
    public void UpdateRecipe(int id, [FromBody] Recipe recipe)
    {
        var existing = _db.Recipes.FirstOrDefault(r => r.Id == id);
        if (existing != null)
        {
            existing.Name = recipe.Name;
            existing.Description = recipe.Description;
            existing.PreparationTimeMinutes = recipe.PreparationTimeMinutes;
            existing.CategoryId = recipe.CategoryId;
            _db.SaveChanges();
        }
    }

    // 10
    [HttpGet("search")]
    public Recipe[] Search(string? name, int? maxTime, string? category)
    {
        var q = _db.Recipes.Include(r => r.Category).AsQueryable();
        if (!string.IsNullOrEmpty(name))
            q = q.Where(r => r.Name.Contains(name));
        if (maxTime != null)
            q = q.Where(r => r.PreparationTimeMinutes <= maxTime);
        if (!string.IsNullOrEmpty(category))
            q = q.Where(r => r.Category != null && r.Category.Name.Contains(category));
        return q.ToArray();
    }
}
