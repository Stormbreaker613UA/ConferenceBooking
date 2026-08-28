using ConferenceBooking.API.Middlewares;
using ConferenceBooking.BLL.Models;
using ConferenceBooking.BLL.Services.Implementations;
using ConferenceBooking.BLL.Services.Interfaces;
using ConferenceBooking.DAL.DbContexts;
using ConferenceBooking.DAL.Repositories.Implementations;
using ConferenceBooking.DAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

#region Serilog

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

#endregion

#region Database

builder.Services.AddDbContext<ConferenceBookingDbContext>(options =>
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString(
            "DefaultConnection"));
});

builder.Services
.AddOptions<PricingOptions>()
.Bind(builder.Configuration.GetSection("Pricing"))
.ValidateDataAnnotations()
.Validate(options =>
{
    return options.Rules.All(rule =>
    rule.StartTime < rule.EndTime);
}, "StartTime must be less than EndTime")
.ValidateOnStart();

#endregion

#region Repositories

builder.Services.AddScoped<IConferenceRoomRepository, ConferenceRoomRepository>();

builder.Services.AddScoped<IBookingRepository, BookingRepository>();

builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();

builder.Services.AddScoped<IServiceRepository, ServiceRepository>();

#endregion

#region Services

builder.Services.AddScoped<IConferenceRoomService, ConferenceRoomService>();

builder.Services.AddScoped<IBookingService, BookingService>();

builder.Services.AddScoped<ICustomerService, CustomerService>();

builder.Services.AddScoped<IReportService, ReportService>();

builder.Services.AddScoped<IPriceCalculator, PriceCalculator>();

#endregion

#region Controllers

builder.Services.AddControllers();

#endregion

#region Swagger

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen(options =>
{
    options.EnableAnnotations();
});

#endregion

var app = builder.Build();

#region Middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

#endregion

app.Run();