using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Pierres.Models
{
  public class Treat
    {
      public Treat()
      {
        this.Flavors = new HashSet<TreatFlavor>();
      }
      public int TreatId { get; set; }
      [Required, StringLength(80)]
      public string Type { get; set; } = string.Empty;
      [StringLength(2048)]
      public string? ImageUrl { get; set; }
      [StringLength(1000)]
      public string? Ingredients { get; set; }
      public long PriceCents { get; set; }
      public virtual ICollection<TreatFlavor> Flavors { get; set; }

  }
}
