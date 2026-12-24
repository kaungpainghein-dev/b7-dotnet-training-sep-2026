using System;
using System.Collections.Generic;

namespace Book.DataAccess.AppDbContextModels;

public partial class TblOrder
{
    public int OrderId { get; set; }

    public string OrderNo { get; set; } = null!;

    public string CustomerId { get; set; } = null!;

    public int BookId { get; set; }

    public int Quantity { get; set; }

    public decimal UnitPrice { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime OrderDate { get; set; }

    public bool DeleteFlag { get; set; }

    public virtual TblBook Book { get; set; } = null!;
}
