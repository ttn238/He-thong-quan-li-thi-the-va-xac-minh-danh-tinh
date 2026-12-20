using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

public class MissingPersonConfiguration : IEntityTypeConfiguration<MissingPerson>
{
    public void Configure(EntityTypeBuilder<MissingPerson> b)
    {
        b.ToTable("HoSoNguoiMatTich", tb =>
        {
            tb.HasTrigger("trg_HoSoMatTich_KiemTra");
            tb.HasTrigger("trg_Audit_HoSoNguoiMatTich");
        });
        b.HasKey(x => x.MaHoSoMatTich);

        b.Property(x => x.HoTen).HasMaxLength(150).IsRequired();
        b.Property(x => x.NgaySinh).HasColumnType("date");
        b.Property(x => x.GioiTinh).HasMaxLength(10);
        b.Property(x => x.ThoiGianMatTich);
        b.Property(x => x.NoiMatTich).HasMaxLength(255);
        b.Property(x => x.TrangThai).HasMaxLength(30).IsRequired().HasDefaultValue("DangTimKiem");
        b.Property(x => x.ChieuCao).HasColumnType("decimal(5,2)");
        b.Property(x => x.DacDiemNhanDang).HasColumnType("nvarchar(max)");
        b.Property(x => x.MaNguoiTao);

        b.HasOne(x => x.NguoiTao)
         .WithMany()
         .HasForeignKey(x => x.MaNguoiTao)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasMany(x => x.NguoiThans)
         .WithOne(x => x.HoSoMatTich)
         .HasForeignKey(x => x.MaHoSoMatTich)
         .OnDelete(DeleteBehavior.Cascade);

        b.HasMany(x => x.HinhAnhs)
         .WithOne()
         .HasForeignKey(x => x.MaHoSoMatTich)
         .OnDelete(DeleteBehavior.NoAction);
    }
}

public class RelativeConfiguration : IEntityTypeConfiguration<Relative>
{
    public void Configure(EntityTypeBuilder<Relative> b)
    {
        b.ToTable("NguoiThan", tb => tb.HasTrigger("trg_Audit_NguoiThan"));
        b.HasKey(x => x.MaNguoiThan);

        b.Property(x => x.HoTen).HasMaxLength(150).IsRequired();
        b.Property(x => x.QuanHe).HasMaxLength(50);
        b.Property(x => x.SoDienThoai).HasMaxLength(15);
        b.Property(x => x.DiaChi).HasMaxLength(255);
    }
}
