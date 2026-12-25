using System;
using System.Collections.Generic;

namespace Book.DataAccess.AppDbContextModels;

public partial class TblBook
{
    public int BookId { get; set; }

    public string Title { get; set; } = null!;

    public decimal Price { get; set; }

    public bool DeleteFlag { get; set; }

    public int AuthorId { get; set; }

    public virtual TblAuthor Author { get; set; } = null!;

    public virtual ICollection<TblOrder> TblOrders { get; set; } = new List<TblOrder>();
}
