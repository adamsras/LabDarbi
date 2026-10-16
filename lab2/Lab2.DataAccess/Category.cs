using System.ComponentModel.DataAnnotations;

namespace Lab2.DataAccess;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public List<Recipe> Recipes { get; set; } = new();
}
