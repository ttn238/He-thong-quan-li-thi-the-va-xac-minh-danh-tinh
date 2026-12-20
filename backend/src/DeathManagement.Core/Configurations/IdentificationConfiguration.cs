using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

/// <summary>
/// EF Core fluent mapping cho bảng DoiSanh (Task 9.1 / QLTT-85).
/// </summary>
public class IdentificationConfiguration : IEntityTypeConfiguration<Identification>
{
    public void Configure(EntityTypeBuilder<Identification> b)
    {
        b.ToTable("DoiSanh", tb =>
        {
            tb.HasTrigger("trg_DoiSanh_KiemTra");
            tb.HasTrigger("trg_Audit_DoiSanh");
        });

        b.HasKey(x => x.MaDoiSanh);

        b.Property(x => x.TieuChi).HasMaxLength(255);
        b.Property(x => x.ThoiGianYeuCau).IsRequired();
        b.Property(x => x.DiemDoiSanh).HasPrecision(5, 2);
        b.Property(x => x.MucDoPhuHop).HasMaxLength(30);
        b.Property(x => x.TrangThai)
         .HasMaxLength(30)
         .IsRequired()
         .HasDefaultValue(Identification.StatusChoXuLy);

        b.Property(x => x.MaHoSoThiThe).IsRequired();
        b.Property(x => x.MaHoSoMatTich).IsRequired();
        b.Property(x => x.MaTaiKhoanYeuCau).IsRequired();

        b.HasIndex(x => new { x.MaHoSoThiThe, x.MaHoSoMatTich })
         .IsUnique()
         .HasDatabaseName("UQ_DoiSanh_Cap");

        b.HasOne(x => x.HoSoThiThe)
         .WithMany()
         .HasForeignKey(x => x.MaHoSoThiThe)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.HoSoMatTich)
         .WithMany()
         .HasForeignKey(x => x.MaHoSoMatTich)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.TaiKhoanYeuCau)
         .WithMany()
         .HasForeignKey(x => x.MaTaiKhoanYeuCau)
         .OnDelete(DeleteBehavior.NoAction);
    }
}
