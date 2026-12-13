using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

public class ObjectCategoryConfiguration : IEntityTypeConfiguration<ObjectCategory>
{
    public void Configure(EntityTypeBuilder<ObjectCategory> b)
    {
        b.ToTable("LoaiDoVat");
        b.HasKey(x => x.MaLoaiDoVat);
        b.Property(x => x.TenLoai).HasMaxLength(100).IsRequired();
        b.HasIndex(x => x.TenLoai).IsUnique();
    }
}

public class ObjectItemConfiguration : IEntityTypeConfiguration<ObjectItem>
{
    public void Configure(EntityTypeBuilder<ObjectItem> b)
    {
        b.ToTable("DoVatCaNhan", tb => tb.HasTrigger("trg_Audit_DoVatCaNhan"));
        b.HasKey(x => x.MaDoVat);

        b.Property(x => x.Ten).HasMaxLength(150).IsRequired();
        b.Property(x => x.MoTa).HasMaxLength(500);
        b.Property(x => x.TinhTrang).HasMaxLength(100);
        b.Property(x => x.MaHoSoThiThe).IsRequired();
        b.Property(x => x.MaLoaiDoVat).IsRequired();

        b.HasOne(x => x.HoSoThiThe)
         .WithMany()
         .HasForeignKey(x => x.MaHoSoThiThe)
         .OnDelete(DeleteBehavior.NoAction);

        b.HasOne(x => x.LoaiDoVat)
         .WithMany(x => x.DoVatCaNhans)
         .HasForeignKey(x => x.MaLoaiDoVat)
         .OnDelete(DeleteBehavior.NoAction);
    }
}

