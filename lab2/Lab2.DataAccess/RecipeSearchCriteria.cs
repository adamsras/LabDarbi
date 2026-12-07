namespace Lab2.DataAccess;

public class RecipeSearchCriteria
{
    public string? Name { get; set; }
    public string? Description { get; set; }
    public string? IngredientName { get; set; }
    public Category? Category { get; set; }
    public int? MaxPreparationTime { get; set; }
}
