using Lab5.RecipesData.Models;

namespace Lab5.RecipesData.Interfaces
{
    public interface ICategoryDataRepository
    {
        Task<Category[]> GetListAsync();
    }
}
