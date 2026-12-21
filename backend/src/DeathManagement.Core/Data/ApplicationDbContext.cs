using DeathManagement.API.Entities;
using Microsoft.EntityFrameworkCore;
using Image = DeathManagement.API.Entities.Image;
using Body = DeathManagement.API.Entities.Body;

namespace DeathManagement.API.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Permission> Permissions => Set<Permission>();
    public DbSet<RolePermission> RolePermissions => Set<RolePermission>();
    public DbSet<Image> Images => Set<Image>();
    public DbSet<Body> Bodies => Set<Body>();
    public DbSet<BodyCharacteristic> BodyCharacteristics => Set<BodyCharacteristic>();
    public DbSet<ObjectCategory> ObjectCategories => Set<ObjectCategory>();
    public DbSet<ObjectItem> ObjectItems => Set<ObjectItem>();
    public DbSet<MissingPerson> MissingPersons => Set<MissingPerson>();
    public DbSet<CitizenProfile> Citizens => Set<CitizenProfile>();
    public DbSet<Relative> Relatives => Set<Relative>();
    public DbSet<StorageLocation> StorageLocations => Set<StorageLocation>();
    public DbSet<Identification> Identifications => Set<Identification>();
    public DbSet<Verification> Verifications => Set<Verification>();
    public DbSet<Handover> Handovers => Set<Handover>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<LoginHistory> LoginHistories => Set<LoginHistory>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<ReceivingAgency> ReceivingAgencies => Set<ReceivingAgency>();
    public DbSet<DviRecord> DviRecords => Set<DviRecord>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        mb.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}
