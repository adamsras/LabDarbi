using Lab5.RecipesData.Interfaces;
using Lab5.RecipesData.Models;

namespace Lab5.RecipesData.Services
{
    public class RecipeDataRepository : IRecipeDataRepository
    {
        private readonly IRecipeApiClient _apiClient;

        public RecipeDataRepository(IRecipeApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<Recipe[]> GetListAsync()
        {
            return _apiClient.GetItemsAsync<Recipe>(RecipeApiConstants.RecipesUrl);
        }

        public Task<Recipe[]> SearchAsync(string? name, string? description, string? ingredient)
        {
            var url = $"{RecipeApiConstants.RecipesUrl}/search" +
                $"?name={Uri.EscapeDataString(name ?? string.Empty)}" +
                $"&description={Uri.EscapeDataString(description ?? string.Empty)}" +
                $"&ingredient={Uri.EscapeDataString(ingredient ?? string.Empty)}";
            return _apiClient.GetItemsAsync<Recipe>(url);
        }

        public Task<Ingredient[]> GetIngredientsAsync(int recipeId)
        {
            return _apiClient.GetItemsAsync<Ingredient>(
                $"{RecipeApiConstants.RecipesUrl}/{recipeId}/{RecipeApiConstants.IngredientsUrl}");
        }

        public Task UpdateRecipeAsync(Recipe recipe)
        {
            return _apiClient.UpdateItemAsync($"{RecipeApiConstants.RecipesUrl}/{recipe.Id}", recipe);
        }
    }
}
