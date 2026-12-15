using CarRentalManagement.Api.Data;
using CarRentalManagement.Api.Services.VehicleServices;
using CarRentalManagement.Api.Services.CustomerServices;
using CarRentalManagement.Api.Services.AgencyServices;
using CarRentalManagement.Api.Services.RentServices;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<CarRentalDataStore>();
builder.Services.AddScoped<IVehicleService, VehicleService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IAgencyService, AgencyService>();
builder.Services.AddScoped<IRentService, RentService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
