using System;
using System.Collections.Generic;
using System.Text;

namespace Book.Domain.Features.OrderFeature;

// Request body for buying a book (POST /api/Order/buy)
public class BuyBookRequest
{
    public string CustomerId { get; set; } = string.Empty; // e.g. "customer-123"
    public string? FullName { get; set; }
    public int BookId { get; set; }
    public int Quantity { get; set; }
}

// Response returned after buying a book
public class BuyBookResponse
{
    public int OrderId { get; set; }
    public string OrderNo { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
}
