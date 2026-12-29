using System.ComponentModel.DataAnnotations;

namespace Lab4.WebAPI.Models;

public class IngredientUpdateDto
{
    [Required, StringLength(100)]
    public string Name { get; set; } = string.Empty;

    // Kolonna ir decimal(10,2)
    [Range(typeof(decimal), "0.01", "99999999.99", ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true)]
    public decimal Quantity { get; set; }

    [Required, StringLength(20)]
    public string Unit { get; set; } = string.Empty;
}
