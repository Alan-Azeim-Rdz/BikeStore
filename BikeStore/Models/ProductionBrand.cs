using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class ProductionBrand
{
    public int BrandId { get; set; }

    public string BrandName { get; set; } = null!;

    public virtual ICollection<ProductionProduct> ProductionProducts { get; set; } = new List<ProductionProduct>();
}
