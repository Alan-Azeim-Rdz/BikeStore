using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class ProductionProduct
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public int BrandId { get; set; }

    public int CategoryId { get; set; }

    public short ModelYear { get; set; }

    public decimal ListPrice { get; set; }

    public virtual ProductionBrand Brand { get; set; } = null!;

    public virtual ProductionCategory Category { get; set; } = null!;

    public virtual ICollection<ProductionStock> ProductionStocks { get; set; } = new List<ProductionStock>();

    public virtual ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();
}
