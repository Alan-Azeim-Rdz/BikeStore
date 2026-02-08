using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class SalesOrder
{
    public int OrderId { get; set; }

    public int? CustomerId { get; set; }

    public byte OrderStatus { get; set; }

    public DateOnly OrderDate { get; set; }

    public DateOnly RequiredDate { get; set; }

    public DateOnly? ShippedDate { get; set; }

    public int StoreId { get; set; }

    public int StaffId { get; set; }

    public virtual SalesCustomer? Customer { get; set; }

    public virtual ICollection<SalesOrderItem> SalesOrderItems { get; set; } = new List<SalesOrderItem>();

    public virtual SalesStaff Staff { get; set; } = null!;

    public virtual SalesStore Store { get; set; } = null!;
}
