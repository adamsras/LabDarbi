using Lab2.DataAccess.Interfaces;

namespace Lab2.DataAccess.Services;

public class CategoryRepositoryService : ICategoryRepository
{
    private readonly RecipeDbContext _db;

    public CategoryRepositoryService(RecipeDbContext db)
    {
        _db = db;
    }

    public IEnumerable<Category> GetAll()
    {
        return _db.Categories.OrderBy(c => c.Name).ToList();
    }
}
