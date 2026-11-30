using System.ComponentModel.DataAnnotations;

namespace Pierres.Models;

public class BakeryOrder
{
    public int BakeryOrderId { get; set; }
    [Required]
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    [Required, StringLength(20)]
    public string Status { get; set; } = "Placed";
    public long TotalCents { get; set; }
    public ICollection<BakeryOrderItem> Items { get; set; } = new List<BakeryOrderItem>();
}

public class BakeryOrderItem
{
    public int BakeryOrderItemId { get; set; }
    public int BakeryOrderId { get; set; }
    public BakeryOrder Order { get; set; } = null!;
    [Required, StringLength(80)]
    public string TreatName { get; set; } = string.Empty;
    public int TreatId { get; set; }
    public long UnitPriceCents { get; set; }
    public int Quantity { get; set; }
}
