using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ConferenceBooking.DAL.DbContexts;

public class ConferenceBookingDbContextFactory : IDesignTimeDbContextFactory<ConferenceBookingDbContext>
{
    public ConferenceBookingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ConferenceBookingDbContext>();

        // Use the same connection string as in ConferenceBooking/appsettings.json for design-time migrations.
        var connectionString = "Host=localhost;Port=5432;Database=ConferenceBookingDb;Username=postgres;Password=postgres";
        optionsBuilder.UseNpgsql(connectionString);

        return new ConferenceBookingDbContext(optionsBuilder.Options);
    }
}
