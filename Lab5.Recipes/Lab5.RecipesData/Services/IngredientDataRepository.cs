using Lab5.RecipesData.Interfaces;
using Lab5.RecipesData.Models;

namespace Lab5.RecipesData.Services
{
    public class IngredientDataRepository : IIngredientDataRepository
    {
        private readonly IRecipeApiClient _apiClient;

        public IngredientDataRepository(IRecipeApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task UpdateIngredientAsync(int recipeId, Ingredient ingredient)
        {
            return _apiClient.UpdateItemAsync(IngredientUrl(recipeId, ingredient.Id), ingredient);
        }

        public Task DeleteIngredientAsync(int recipeId, int ingredientId)
        {
            return _apiClient.DeleteItemAsync(IngredientUrl(recipeId, ingredientId));
        }

        private static string IngredientUrl(int recipeId, int ingredientId) =>
            $"{RecipeApiConstants.RecipesUrl}/{recipeId}/{RecipeApiConstants.IngredientsUrl}/{ingredientId}";
    }
}
