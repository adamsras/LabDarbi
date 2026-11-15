using Lab2.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab3.WebAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
    private readonly RecipeDbContext _db;

    public CategoriesController()
    {
        _db = new RecipeDbContext();
    }

    [HttpGet]
    public Category[] GetCategories()
    {
        return _db.Categories.ToArray();
    }

    [HttpGet("{id}")]
    public Category? GetCategory(int id)
    {
        return _db.Categories.FirstOrDefault(c => c.Id == id);
    }

    [HttpPost]
    public void Post([FromBody] Category category)
    {
        _db.Categories.Add(category);
        _db.SaveChanges();
    }

    [HttpPut("{id}")]
    public void UpdateCategory(int id, [FromBody] Category category)
    {
        var existing = _db.Categories.FirstOrDefault(c => c.Id == id);
        if (existing != null)
        {
            existing.Name = category.Name;
            existing.Description = category.Description;
            _db.SaveChanges();
        }
    }

    // receptes paliek, CategoryId = null
    [HttpDelete("{id}")]
    public void DeleteCategory(int id)
    {
        var category = _db.Categories.Include(c => c.Recipes).FirstOrDefault(c => c.Id == id);
        if (category != null)
        {
            _db.Categories.Remove(category);
            _db.SaveChanges();
        }
    }
}
