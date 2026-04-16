using MedSoftware.Data;
using MedSoftware.Extension;
using MedSoftware.IRepositories;
using MedSoftware.IServices;
using MedSoftware.Pipelines.Appointments;
using MedSoftware.Projections.Payments;
using MedSoftware.Repositories;
using MedSoftware.Services;
using MedSoftware.Strategies;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);


builder.Services.AddDbContext<MedSoftwareDbContext>(options =>
    options.UseSqlite("Data Source=medsoftware.db"));

builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.Services.AddScoped<IPatientRepository, PatientRepository>();
builder.Services.AddScoped<IAppointmentRepository, AppointmentRepository>();

builder.Services.AddScoped<IPatientService, PatientService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();

builder.Services.AddPaymentStrategiesByReflection();

builder.Services.AddScoped<IAppointmentCreateFilter, PatientExistsFilter>();
builder.Services.AddScoped<IAppointmentCreateFilter, DateInFutureFilter>();
builder.Services.AddScoped<IAppointmentCreateFilter, SlotConflictFilter>();
builder.Services.AddScoped<AppointmentCreatePipeline>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPaymentService, PaymentService>();
builder.Services.AddSingleton<PatientPaymentsProjectionStore>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MedSoftwareDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}


app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

app.Run();
