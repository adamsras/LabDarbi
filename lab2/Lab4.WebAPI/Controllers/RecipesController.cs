using Lab2.DataAccess;
using Lab2.DataAccess.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab4.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RecipesController : ControllerBase
{
    private readonly IRecipeRepository _repo;

    public RecipesController(IRecipeRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public IEnumerable<Recipe> GetAll()
    {
        return _repo.GetAll();
    }

    [HttpGet("{id}")]
    public ActionResult<Recipe> GetById(int id)
    {
        var r = _repo.GetById(id);
        return r == null ? NotFound() : r;
    }

    [HttpGet("{id}/ingredients")]
    public IEnumerable<Ingredient> GetIngredients(int id)
    {
        return _repo.GetIngredientsByRecipeId(id);
    }

    [HttpPost]
    public ActionResult<int> Add([FromBody] Recipe recipe)
    {
        var id = _repo.Add(recipe);
        return CreatedAtAction(nameof(GetById), new { id }, id);
    }

    [HttpPut("{id}")]
    public IActionResult Update(int id, [FromBody] Recipe recipe)
    {
        if (_repo.GetById(id) == null)
        {
            return NotFound();
        }

        recipe.Id = id;
        _repo.Update(recipe);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        if (_repo.GetById(id) == null)
        {
            return NotFound();
        }

        _repo.Delete(id);
        return NoContent();
    }

    [HttpGet("search")]
    public IEnumerable<Recipe> Search(string? name, string? description, string? ingredient, int? maxTime)
    {
        return _repo.Search(new RecipeSearchCriteria
        {
            Name = name,
            Description = description,
            IngredientName = ingredient,
            MaxPreparationTime = maxTime
        });
    }
}
