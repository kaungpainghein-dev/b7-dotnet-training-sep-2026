namespace Sep2026.WalletShop.Features.SaleFeature
{
    public class PointEventParamDto
    {
        public UserDto  User        { get; set; } = null!;
        public string   EventKey    { get; set; } = string.Empty;
        public decimal  TotalAmount { get; set; }
        public string   ReferenceId { get; set; } = string.Empty;
        public string   Context     { get; set; } = string.Empty;
    }
}
