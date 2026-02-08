using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class ProductionStock
{
    public int StoreId { get; set; }

    public int ProductId { get; set; }

    public int? Quantity { get; set; }

    public virtual ProductionProduct Product { get; set; } = null!;

    public virtual SalesStore Store { get; set; } = null!;
}
