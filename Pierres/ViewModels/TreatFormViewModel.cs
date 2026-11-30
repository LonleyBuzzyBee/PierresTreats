using System.ComponentModel.DataAnnotations;

namespace Pierres.ViewModels;

public class TreatFormViewModel
{
    [Required, StringLength(80)]
    [Display(Name = "Treat name")]
    public string Type { get; set; } = string.Empty;

    [Url, StringLength(2048)]
    [Display(Name = "Image URL")]
    public string? ImageUrl { get; set; }

    [StringLength(1000)]
    public string? Ingredients { get; set; }

    [Range(typeof(decimal), "0.01", "99999.99")]
    [Display(Name = "Price (USD)")]
    public decimal Price { get; set; }

    [Display(Name = "Flavor")]
    public int? FlavorId { get; set; }
}
