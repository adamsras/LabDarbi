using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Lab2.DataAccess;

public class Category
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [JsonIgnore]
    public List<Recipe> Recipes { get; set; } = new();
}
