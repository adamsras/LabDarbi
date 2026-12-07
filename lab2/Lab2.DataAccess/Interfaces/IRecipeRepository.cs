namespace Lab2.DataAccess.Interfaces;

public interface IRecipeRepository
{
    IEnumerable<Recipe> GetAll();
    Recipe? GetById(int id);
    int Add(Recipe recipe);
    void Update(Recipe recipe);
    void Delete(int id);
    IEnumerable<Ingredient> GetIngredientsByRecipeId(int recipeId);
    IEnumerable<Recipe> Search(RecipeSearchCriteria criteria);
}
