namespace Lab2.DataAccess.Interfaces;

public interface IIngredientRepository
{
    Ingredient? GetRecipeIngredient(int recipeId, int ingredientId);
    bool Update(int recipeId, Ingredient ingredient);
    bool Delete(int recipeId, int ingredientId);
}
