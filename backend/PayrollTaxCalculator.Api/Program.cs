using Microsoft.OpenApi.Models;
using PayrollTaxCalculator.Application.UseCases.CalculateIncomeTax;
using PayrollTaxCalculator.Domain.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Payroll Tax Calculator API",
        Version = "v1",
        Description = "API for calculating income tax on payroll",
        Contact = new OpenApiContact
        {
            Name = "Payroll Tax Calculator Team",
            Email = "support@payrolltaxcalculator.com"
        }
    });
});

builder.Services.AddOptions<TaxSettings>()
    .Bind(builder.Configuration.GetSection(TaxSettings.SectionName))
    .ValidateDataAnnotations()
    .ValidateOnStart();

builder.Services.AddScoped<IIncomeTaxCalculator, IncomeTaxCalculator>();
builder.Services.AddScoped<ICalculateIncomeTaxUseCase, CalculateIncomeTaxUseCase>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngularApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200")
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Payroll Tax Calculator API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAngularApp");
app.UseAuthorization();
app.MapControllers();

app.Run();

public partial class Program { }
