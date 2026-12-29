using System.ComponentModel.DataAnnotations;

namespace Lab2.DataAccess;

public class Recipe
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    [Range(0, 1440)]
    public int PreparationTimeMinutes { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }

    public List<Ingredient> Ingredients { get; set; } = new();
}
