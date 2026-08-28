using ConferenceBooking.DAL.Entities;
using Microsoft.EntityFrameworkCore;

namespace ConferenceBooking.DAL.DbContexts;

public class ConferenceBookingDbContext : DbContext
{
    public ConferenceBookingDbContext(
        DbContextOptions<ConferenceBookingDbContext> options)
        : base(options)
    {
    }

    public override Task<int> SaveChangesAsync(
        CancellationToken ct = default)
    {
        foreach (var entry in ChangeTracker.Entries<AuditableEntity>())
        {
            switch (entry.State)
            {
                case EntityState.Added:
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                    break;

                case EntityState.Modified:
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                    break;

                case EntityState.Deleted:
                    entry.State = EntityState.Modified;
                    entry.Entity.IsDeleted = true;
                    entry.Entity.DeletedAt = DateTime.UtcNow;
                    break;
            }
        }

        return base.SaveChangesAsync(ct);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<ConferenceRoom>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            e.Property(x => x.HourlyRate)
                .HasPrecision(18, 2);

            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Customer>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(200);

            e.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(256);

            e.HasIndex(x => x.Email)
                .IsUnique();

            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Service>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            e.Property(x => x.Price)
                .HasPrecision(18, 2);

            e.HasQueryFilter(x => !x.IsDeleted);
        });

        modelBuilder.Entity<Booking>(e =>
        {
            e.HasKey(x => x.Id);

            e.Property(x => x.TotalPrice)
                .HasPrecision(18, 2);

            e.HasIndex(x => x.ConferenceRoomId);

            e.HasIndex(x => x.StartTime);

            e.HasIndex(x => x.EndTime);

            e.HasQueryFilter(x => !x.IsDeleted);

            e.HasOne(x => x.ConferenceRoom)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.ConferenceRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            e.HasOne(x => x.Customer)
                .WithMany(x => x.Bookings)
                .HasForeignKey(x => x.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<ConferenceRoomAvailableService>(e =>
        {
            e.HasKey(x => new
            {
                x.ConferenceRoomId,
                x.ServiceId
            });

            e.HasOne(x => x.ConferenceRoom)
                .WithMany(x => x.ConferenceRoomServices)
                .HasForeignKey(x => x.ConferenceRoomId);

            e.HasOne(x => x.Service)
                .WithMany(x => x.ConferenceRoomServices)
                .HasForeignKey(x => x.ServiceId);
        });

        modelBuilder.Entity<BookingSelectedService>(e =>
        {
            e.HasKey(x => new
            {
                x.BookingId,
                x.ServiceId
            });

            e.HasOne(x => x.Booking)
                .WithMany(x => x.SelectedServices)
                .HasForeignKey(x => x.BookingId);

            e.HasOne(x => x.Service)
                .WithMany(x => x.BookingServices)
                .HasForeignKey(x => x.ServiceId);
        });

        SeedServices(modelBuilder);
    }

    private static void SeedServices(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Service>().HasData(
            new Service
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Projector",
                Price = 500
            },
            new Service
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Wi-Fi",
                Price = 300
            },
            new Service
            {
                Id = Guid.Parse("33333333-3333-3333-3333-333333333333"),
                Name = "Sound",
                Price = 700
            });
    }

    public DbSet<ConferenceRoom> ConferenceRooms => Set<ConferenceRoom>();
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<ConferenceRoomAvailableService> ConferenceRoomAvailableServices
        => Set<ConferenceRoomAvailableService>();
    public DbSet<BookingSelectedService> BookingSelectedServices
        => Set<BookingSelectedService>();
}
