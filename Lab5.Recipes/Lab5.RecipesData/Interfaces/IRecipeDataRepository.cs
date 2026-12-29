using Lab5.RecipesData.Models;

namespace Lab5.RecipesData.Interfaces
{
    public interface IRecipeDataRepository
    {
        Task<Recipe[]> GetListAsync();
        Task<Recipe[]> SearchAsync(string? name, string? description, string? ingredient);
        Task<Ingredient[]> GetIngredientsAsync(int recipeId);
        Task UpdateRecipeAsync(Recipe recipe);
    }
}
