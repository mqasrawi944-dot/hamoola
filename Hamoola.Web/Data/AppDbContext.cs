using Hamoola.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Hamoola.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : IdentityDbContext<AppUser, IdentityRole<int>, int>(options)
{
    public DbSet<DriverProfile> Drivers => Set<DriverProfile>();
    public DbSet<Truck> Trucks => Set<Truck>();
    public DbSet<CompanyProfile> Companies => Set<CompanyProfile>();
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Load> Loads => Set<Load>();
    public DbSet<Bid> Bids => Set<Bid>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<Notification> Notifications => Set<Notification>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);

        // جداول Identity بأسماء أبسط
        b.Entity<AppUser>().ToTable("Users");
        b.Entity<IdentityRole<int>>().ToTable("Roles");
        b.Entity<IdentityUserRole<int>>().ToTable("UserRoles");
        b.Entity<IdentityUserClaim<int>>().ToTable("UserClaims");
        b.Entity<IdentityUserLogin<int>>(e => { e.ToTable("UserLogins"); e.Property(x => x.LoginProvider).HasMaxLength(128); e.Property(x => x.ProviderKey).HasMaxLength(128); });
        b.Entity<IdentityUserToken<int>>(e => { e.ToTable("UserTokens"); e.Property(x => x.LoginProvider).HasMaxLength(128); e.Property(x => x.Name).HasMaxLength(128); });
        b.Entity<IdentityRoleClaim<int>>().ToTable("RoleClaims");

        // المستخدم إله ملف سائق أو ملف شركة (واحد لواحد)
        b.Entity<DriverProfile>(e =>
        {
            e.ToTable("Drivers");
            e.Property(x => x.UserId).ValueGeneratedNever();
            e.HasOne(x => x.User).WithOne(x => x.Driver).HasForeignKey<DriverProfile>(x => x.UserId);
            e.HasIndex(x => x.NationalId).IsUnique();
        });
        b.Entity<CompanyProfile>(e =>
        {
            e.ToTable("Companies");
            e.Property(x => x.UserId).ValueGeneratedNever();
            e.HasOne(x => x.User).WithOne(x => x.Company).HasForeignKey<CompanyProfile>(x => x.UserId);
            e.HasIndex(x => x.CommercialReg).IsUnique();
        });

        b.Entity<Truck>(e =>
        {
            e.HasOne(x => x.Driver).WithOne(x => x.Truck).HasForeignKey<Truck>(x => x.DriverId);
            e.HasIndex(x => x.Plate).IsUnique();
        });

        // كل نوع وثيقة مرة وحدة لكل مستخدم
        b.Entity<Document>().HasIndex(x => new { x.UserId, x.Type }).IsUnique();

        b.Entity<Load>(e =>
        {
            e.HasOne(x => x.Company).WithMany(x => x.Loads).HasForeignKey(x => x.CompanyId).OnDelete(DeleteBehavior.Restrict);
            e.HasIndex(x => new { x.Status, x.LoadDate });
            e.ToTable(t =>
            {
                t.HasCheckConstraint("CK_Loads_Tons", "[Tons] > 0");
                t.HasCheckConstraint("CK_Loads_Price", "[PriceMin] > 0 AND [PriceMax] >= [PriceMin]");
            });
        });

        b.Entity<Bid>(e =>
        {
            e.HasOne(x => x.Load).WithMany(x => x.Bids).HasForeignKey(x => x.LoadId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Driver).WithMany().HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.Restrict);
            // السائق إله عرض واحد على كل حمولة
            e.HasIndex(x => new { x.LoadId, x.DriverId }).IsUnique();
            e.ToTable(t => t.HasCheckConstraint("CK_Bids_Amount", "[Amount] > 0"));
        });

        b.Entity<Trip>(e =>
        {
            e.HasOne(x => x.Load).WithOne(x => x.Trip).HasForeignKey<Trip>(x => x.LoadId).OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.Driver).WithMany().HasForeignKey(x => x.DriverId).OnDelete(DeleteBehavior.Restrict);
            // رحلة وحدة شغالة بنفس الوقت (المراحل 1 لـ 3)
            e.HasIndex(x => x.DriverId, "IX_Trips_OneActivePerDriver").IsUnique().HasFilter("[Stage] >= 1 AND [Stage] <= 3");
        });

        b.Entity<Notification>().HasIndex(x => new { x.UserId, x.CreatedAt });
    }
}
