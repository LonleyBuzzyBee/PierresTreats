using System.ComponentModel.DataAnnotations;

namespace Pierres.Models;

public class CartItem
{
    public int CartItemId { get; set; }
    [Required]
    public string UserId { get; set; } = string.Empty;
    public int TreatId { get; set; }
    public Treat Treat { get; set; } = null!;
    [Range(1, 99)]
    public int Quantity { get; set; } = 1;
}
