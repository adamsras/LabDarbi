using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;

namespace Lab2.DataAccess;

public class Ingredient
{
    [Key]
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Precision(10, 2)]
    public decimal Quantity { get; set; }

    [Required, StringLength(20)]
    public string Unit { get; set; } = string.Empty;

    public int RecipeId { get; set; }

    [JsonIgnore]
    public Recipe? Recipe { get; set; }
}
