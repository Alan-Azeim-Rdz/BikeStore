using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class SalesStore
{
    public int StoreId { get; set; }

    public string StoreName { get; set; } = null!;

    public string? Phone { get; set; }

    public string? Email { get; set; }

    public string? Street { get; set; }

    public string? City { get; set; }

    public string? State { get; set; }

    public string? ZipCode { get; set; }

    public virtual ICollection<ProductionStock> ProductionStocks { get; set; } = new List<ProductionStock>();

    public virtual ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();

    public virtual ICollection<SalesStaff> SalesStaffs { get; set; } = new List<SalesStaff>();
}
