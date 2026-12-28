using Clinic.Data;
using Clinic.Data.Repositories.DoctorDays;
using Clinic.Endpoints;
using Clinic.Middlewares;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSwaggerGen();
builder.Services.AddMedicalServiceHandlers();
builder.Services.AddDoctorDayHandlers();
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddDbContext<DataContext>(o =>
    o.UseSqlServer(builder.Configuration.GetConnectionString("Database")));

builder.Services.AddScoped<IDoctorDayRepository, DoctorDayRepository>();

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

var app = builder.Build();

app.UseMiddleware<RequestTimingMiddleware>();
app.UseExceptionHandler();
app.UseStatusCodePages();
app.UseMiddleware<MaintenanceMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapMedicalServiceEndpoints();
app.MapDoctorDayEndpoints();

app.Run();