using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DeathManagement.API.Configurations;

public class HandoverConfiguration : IEntityTypeConfiguration<Handover>
{
    public void Configure(EntityTypeBuilder<Handover> b)
    {
        b.ToTable("BanGiao", tb =>
        {
            tb.HasTrigger("trg_BanGiao_Chen");
            tb.HasTrigger("trg_BanGiao_CapNhat");
            tb.HasTrigger("trg_Audit_BanGiao");
        });

        b.HasKey(x => x.MaBanGiao);

        b.Property(x => x.ThoiGian).IsRequired();
        b.Property(x => x.DiaDiem).HasMaxLength(255);
        b.Property(x => x.TrangThai)
         .HasMaxLength(30)
         .IsRequired()
         .HasDefaultValue(Handover.StatusChoBanGiao);

        b.Property(x => x.MaXacMinh).IsRequired();
        b.Property(x => x.MaNguoiThan).IsRequired();
        b.Property(x => x.MaNguoiGiao).IsRequired();

        b.HasOne(x => x.NguoiGiao)
         .WithMany()
         .HasForeignKey(x => x.MaNguoiGiao)
         .OnDelete(DeleteBehavior.Restrict);
    }
}
