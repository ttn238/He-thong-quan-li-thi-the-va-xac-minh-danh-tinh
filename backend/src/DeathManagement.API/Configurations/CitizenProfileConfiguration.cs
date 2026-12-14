using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

public class CitizenProfileConfiguration : IEntityTypeConfiguration<CitizenProfile>
{
    public void Configure(EntityTypeBuilder<CitizenProfile> b)
    {
        b.ToTable("HoSoCongDan");
        b.HasKey(x => x.MaCongDan);
        b.Property(x => x.CCCD).HasMaxLength(12).IsRequired();
        b.Property(x => x.HoTen).HasMaxLength(150).IsRequired();
        b.Property(x => x.GioiTinh).HasMaxLength(10);
        b.Property(x => x.QueQuan).HasMaxLength(255);
        b.Property(x => x.NoiThuongTru).HasMaxLength(255);
        b.Property(x => x.ChieuCao).HasPrecision(5, 2);
        b.Property(x => x.NhomMau).HasMaxLength(10);
        b.Property(x => x.DacDiemNhanDang).HasMaxLength(500);
        b.Property(x => x.SoDienThoai).HasMaxLength(20);
        b.Property(x => x.NguoiLienHeKhanCap).HasMaxLength(150);
        b.Property(x => x.SDTLienHeKhanCap).HasMaxLength(20);
        b.Property(x => x.AnhChanDung).HasMaxLength(500);
        b.Property(x => x.TrangThai).HasMaxLength(30).IsRequired();
    }
}

