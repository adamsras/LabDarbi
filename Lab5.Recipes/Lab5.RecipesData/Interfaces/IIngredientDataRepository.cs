using Lab5.RecipesData.Models;

namespace Lab5.RecipesData.Interfaces
{
    public interface IIngredientDataRepository
    {
        Task UpdateIngredientAsync(int recipeId, Ingredient ingredient);
        Task DeleteIngredientAsync(int recipeId, int ingredientId);
    }
}
