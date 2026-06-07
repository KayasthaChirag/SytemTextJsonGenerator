using System.Diagnostics;
using SytemTextJsonGenerator.Core;
using SytemTextJsonGenerator.Core.IServices;
using SytemTextJsonGenerator.InfraStructure.Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        // Enable System.Text.Json source generator globally
        options.JsonSerializerOptions.TypeInfoResolver = AppJsonContext.Default;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IMPNPricingService, MPNPricingService>();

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

app.Lifetime.ApplicationStarted.Register(() =>
{
    Process.Start(new ProcessStartInfo
    {
        FileName = $"{app.Urls.FirstOrDefault()}/swagger",
        UseShellExecute = true
    });
});

app.Run();
