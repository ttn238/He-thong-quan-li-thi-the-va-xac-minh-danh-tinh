using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

/// <summary>
/// EF Core fluent mapping cho bảng LichSuDangNhap (Task 11.1 / QLTT-111).
/// </summary>
public class LoginHistoryConfiguration : IEntityTypeConfiguration<LoginHistory>
{
    public void Configure(EntityTypeBuilder<LoginHistory> b)
    {
        b.ToTable("LichSuDangNhap");
        b.HasKey(x => x.MaLichSu);

        b.Property(x => x.TenDangNhap).HasMaxLength(50).IsRequired();
        b.Property(x => x.ThoiGian).IsRequired();
        b.Property(x => x.DiaChiIP).HasMaxLength(45);
        b.Property(x => x.UserAgent).HasMaxLength(500);
        b.Property(x => x.ThanhCong).IsRequired();
        b.Property(x => x.LyDoThatBai).HasMaxLength(255);

        b.HasOne(x => x.TaiKhoan)
         .WithMany()
         .HasForeignKey(x => x.MaTaiKhoan)
         .OnDelete(DeleteBehavior.SetNull);
    }
}
