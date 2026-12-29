namespace Lab5.RecipesData.Interfaces
{
    public interface IRecipeApiClient
    {
        Task<T[]> GetItemsAsync<T>(string url) where T : class;
        Task UpdateItemAsync<T>(string url, T item) where T : class;
        Task DeleteItemAsync(string url);
    }
}
