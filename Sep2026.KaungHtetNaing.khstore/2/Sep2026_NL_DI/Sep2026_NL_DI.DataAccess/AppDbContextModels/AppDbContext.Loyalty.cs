using Microsoft.EntityFrameworkCore;

namespace Sep2026_NL_DI.DataAccess.AppDbContextModels;

// Separate partial file so re-scaffolding AppDbContext.cs will not overwrite this.
public partial class AppDbContext
{
    public virtual DbSet<TblKhstore> TblKhstores { get; set; }
    public virtual DbSet<TblCustomer> TblCustomers { get; set; }
    public virtual DbSet<TblOrder> TblOrders { get; set; }
    public virtual DbSet<TblClaim> TblClaims { get; set; }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblKhstore>(e =>
        {
            e.ToTable("tbl_khstore");
            e.HasKey(x => x.KhstoreId);
            e.Property(x => x.Rowversion).IsRowVersion();
            e.Property(x => x.Price).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<TblCustomer>(e =>
        {
            e.ToTable("tbl_customer");
            e.HasKey(x => x.CustomerId);
            e.Property(x => x.Rowversion).IsRowVersion();
            e.Property(x => x.CurrentBalance).HasColumnType("decimal(18,2)");
            e.HasIndex(x => x.ExternalUserId).IsUnique();
        });

        modelBuilder.Entity<TblOrder>(e =>
        {
            e.ToTable("tbl_order");
            e.HasKey(x => x.OrderId);
            e.Property(x => x.Rowversion).IsRowVersion();
            e.Property(x => x.CustomerPurchaseAmount).HasColumnType("decimal(18,2)");
            e.Property(x => x.BalanceAfter).HasColumnType("decimal(18,2)");
            e.Property(x => x.ReferenceId)
                .HasComputedColumnSql("CONVERT(char(8),[CreatedAt],112)+'_'+CONVERT(varchar(20),[OrderId])", stored: true);
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId);
        });

        modelBuilder.Entity<TblClaim>(e =>
        {
            e.ToTable("tbl_claim");
            e.HasKey(x => x.ClaimId);
            e.Property(x => x.Rowversion).IsRowVersion();
            e.Property(x => x.BalanceAfter).HasColumnType("decimal(18,2)");
            e.Property(x => x.ReferenceId)
                .HasComputedColumnSql("'CLAIM_'+CONVERT(char(8),[CreatedAt],112)+'_'+CONVERT(varchar(20),[ClaimId])", stored: true);
            e.HasOne(x => x.Customer).WithMany().HasForeignKey(x => x.CustomerId);
        });
    }
}

