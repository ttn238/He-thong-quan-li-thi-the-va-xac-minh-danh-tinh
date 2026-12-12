using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

/// <summary>
/// EF Core fluent mapping cho bảng XacMinh (Task 9.9 / QLTT-93).
/// </summary>
public class VerificationConfiguration : IEntityTypeConfiguration<Verification>
{
    public void Configure(EntityTypeBuilder<Verification> b)
    {
        b.ToTable("XacMinh", tb =>
        {
            tb.HasTrigger("trg_XacMinh_Chen");
            tb.HasTrigger("trg_XacMinh_CapNhat");
            tb.HasTrigger("trg_Audit_XacMinh");
        });

        b.HasKey(x => x.MaXacMinh);

        b.Property(x => x.PhuongPhap).HasMaxLength(100);
        b.Property(x => x.ThoiGian).IsRequired();
        b.Property(x => x.TrangThai)
         .HasMaxLength(30)
         .IsRequired()
         .HasDefaultValue(Verification.StatusDangXacMinh);
        b.Property(x => x.KetQua).HasMaxLength(50);
        b.Property(x => x.NhanXet).HasMaxLength(1000);
        b.Property(x => x.MucDoChacChan).HasPrecision(5, 2);
        b.Property(x => x.BangChung).HasColumnType("nvarchar(max)");

        b.Property(x => x.MaDoiSanh).IsRequired();
        b.Property(x => x.MaTaiKhoanThucHien).IsRequired();

        b.HasOne(x => x.DoiSanh)
         .WithMany()
         .HasForeignKey(x => x.MaDoiSanh)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.TaiKhoanThucHien)
         .WithMany()
         .HasForeignKey(x => x.MaTaiKhoanThucHien)
         .OnDelete(DeleteBehavior.NoAction);
    }
}
