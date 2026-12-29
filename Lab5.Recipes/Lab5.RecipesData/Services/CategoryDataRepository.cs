using Lab5.RecipesData.Interfaces;
using Lab5.RecipesData.Models;

namespace Lab5.RecipesData.Services
{
    public class CategoryDataRepository : ICategoryDataRepository
    {
        private readonly IRecipeApiClient _apiClient;

        public CategoryDataRepository(IRecipeApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<Category[]> GetListAsync()
        {
            return _apiClient.GetItemsAsync<Category>(RecipeApiConstants.CategoriesUrl);
        }
    }
}
