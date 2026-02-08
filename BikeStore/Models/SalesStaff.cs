using System;
using System.Collections.Generic;

namespace BikeStore.Models;

public partial class SalesStaff
{
    public int StaffId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string? Phone { get; set; }

    public byte Active { get; set; }

    public int StoreId { get; set; }

    public int? ManagerId { get; set; }

    public virtual ICollection<SalesStaff> InverseManager { get; set; } = new List<SalesStaff>();

    public virtual SalesStaff? Manager { get; set; }

    public virtual ICollection<SalesOrder> SalesOrders { get; set; } = new List<SalesOrder>();

    public virtual SalesStore Store { get; set; } = null!;
}
