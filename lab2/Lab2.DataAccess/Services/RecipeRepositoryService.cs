using Lab2.DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Lab2.DataAccess.Services;

public class RecipeRepositoryService : IRecipeRepository
{
    private readonly RecipeDbContext _db;

    public RecipeRepositoryService(RecipeDbContext db)
    {
        _db = db;
    }

    public IEnumerable<Recipe> GetAll()
    {
        return _db.Recipes.Include(r => r.Category).OrderBy(r => r.Name).ToList();
    }

    public Recipe? GetById(int id)
    {
        return _db.Recipes
            .Include(r => r.Category)
            .Include(r => r.Ingredients)
            .FirstOrDefault(r => r.Id == id);
    }

    public int Add(Recipe recipe)
    {
        _db.Recipes.Add(recipe);
        _db.SaveChanges();
        return recipe.Id;
    }

    public void Update(Recipe recipe)
    {
        var r = _db.Recipes.FirstOrDefault(x => x.Id == recipe.Id);
        if (r == null)
            return;

        r.Name = recipe.Name;
        r.Description = recipe.Description;
        r.PreparationTimeMinutes = recipe.PreparationTimeMinutes;
        r.CategoryId = recipe.CategoryId;
        r.Category = recipe.CategoryId == null ? null : _db.Categories.Find(recipe.CategoryId);

        try
        {
            _db.SaveChanges();
        }
        catch (DbUpdateException)
        {
            _db.Entry(r).Reload();
            throw;
        }
    }

    public void Delete(int id)
    {
        var r = GetById(id);
        if (r == null)
            return;

        _db.Recipes.Remove(r);
        _db.SaveChanges();
    }

    public IEnumerable<Ingredient> GetIngredientsByRecipeId(int recipeId)
    {
        return _db.Ingredients.Where(i => i.RecipeId == recipeId).OrderBy(i => i.Id).ToList();
    }

    public IEnumerable<Recipe> Search(RecipeSearchCriteria c)
    {
        var q = _db.Recipes.Include(r => r.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(c.Name))
        {
            var n = c.Name.Trim();
            q = q.Where(r => r.Name.Contains(n));
        }

        if (!string.IsNullOrWhiteSpace(c.Description))
        {
            var d = c.Description.Trim();
            q = q.Where(r => r.Description != null && r.Description.Contains(d));
        }

        if (!string.IsNullOrWhiteSpace(c.IngredientName))
        {
            var ing = c.IngredientName.Trim();
            q = q.Where(r => r.Ingredients.Any(i => i.Name.Contains(ing)));
        }

        if (c.Category != null)
        {
            var catId = c.Category.Id;
            q = q.Where(r => r.CategoryId == catId);
        }

        if (c.MaxPreparationTime != null)
        {
            var max = c.MaxPreparationTime.Value;
            q = q.Where(r => r.PreparationTimeMinutes <= max);
        }

        return q.OrderBy(r => r.Name).ToList();
    }
}
