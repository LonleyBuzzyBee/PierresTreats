using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pierres.Models
{
  public class Flavor
  {
    public Flavor()
    {
      this.Treats = new HashSet<TreatFlavor>();
    }
    public int FlavorId { get; set; }
    [Required, StringLength(80)]
    public string Type { get; set; } = string.Empty;
    public ICollection<TreatFlavor> Treats { get; }

  }
}
