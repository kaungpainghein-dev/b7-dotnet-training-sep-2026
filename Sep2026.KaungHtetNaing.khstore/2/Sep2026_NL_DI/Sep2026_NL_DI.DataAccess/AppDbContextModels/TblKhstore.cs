namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

/// Product price list. 1 product = 1 price.
public class TblKhstore
{
    public int KhstoreId { get; set; }
    public string Product { get; set; } = null!;
    public decimal Price { get; set; }

    public bool IsDelete { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public byte[] Rowversion { get; set; } = null!;
}
