using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class ProductionCategory
{
    public int CategoryId { get; set; }

    public string CategoryName { get; set; } = null!;

    public virtual ICollection<ProductionProduct> ProductionProducts { get; set; } = new List<ProductionProduct>();
}
