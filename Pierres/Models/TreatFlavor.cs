
namespace Pierres.Models
{
  public class TreatFlavor
  {
    public int TreatFlavorId { get; set; }
    public int FlavorId { get; set; }
    public int TreatId { get; set; }
    public Flavor Flavor { get; set; } = null!;
    public Treat Treat { get; set; } = null!;
  }
}
