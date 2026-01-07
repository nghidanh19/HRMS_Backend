using HRMS_Backend.Configurations;
using HRMS_Backend.Services;

var builder = WebApplication.CreateBuilder(args);

//1. Service Registration

// Bind configuration from appsettings.json
builder.Services.Configure<HRMSDatabaseSettings>(
    builder.Configuration.GetSection("HRMSDatabase"));

// Register Services
builder.Services.AddSingleton<EmployeeService>();

// Configure CORS (Allow Frontend to access Backend)
builder.Services.AddCors(options => {
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader());
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// 2. Middleware

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

// Serve Static Files
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();