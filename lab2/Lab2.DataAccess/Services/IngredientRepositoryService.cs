using Lab2.DataAccess.Interfaces;

namespace Lab2.DataAccess.Services;

public class IngredientRepositoryService : IIngredientRepository
{
    private readonly RecipeDbContext _db;

    public IngredientRepositoryService(RecipeDbContext db)
    {
        _db = db;
    }

    // Abi Id, lai nevar labot citas receptes sastāvdaļu
    public Ingredient? GetRecipeIngredient(int recipeId, int ingredientId)
    {
        return _db.Ingredients.FirstOrDefault(i => i.Id == ingredientId && i.RecipeId == recipeId);
    }

    public bool Update(int recipeId, Ingredient ingredient)
    {
        var existing = GetRecipeIngredient(recipeId, ingredient.Id);
        if (existing == null)
            return false;

        existing.Name = ingredient.Name;
        existing.Quantity = ingredient.Quantity;
        existing.Unit = ingredient.Unit;
        _db.SaveChanges();
        return true;
    }

    public bool Delete(int recipeId, int ingredientId)
    {
        var existing = GetRecipeIngredient(recipeId, ingredientId);
        if (existing == null)
            return false;

        _db.Ingredients.Remove(existing);
        _db.SaveChanges();
        return true;
    }
}
