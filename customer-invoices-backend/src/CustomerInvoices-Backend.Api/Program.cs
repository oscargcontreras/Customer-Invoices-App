using CustomerInvoices_Backend.Api.Infraestructure;
using CustomerInvoices_Backend.Application;
using CustomerInvoices_Backend.Infrastructure;
using CustomerInvoices_Backend.Infrastructure.Persistence.Seeders;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>() ?? [];

builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(allowedOrigins)
    .AllowAnyHeader()
    .AllowAnyMethod()));

//Integrar la configuración del quartz
builder.Services.AddQuartzConfiguration(builder.Configuration, builder.Environment);

var app = builder.Build();

if (app.Configuration.GetValue<bool>("SeedDatabase"))
{
    using var scope = app.Services.CreateScope();
    var created = await scope.ServiceProvider.GetRequiredService<DatabaseSeeder>().SeedAsync();
    app.Logger.LogInformation("Seeder: {Created} clientes creados.", created);
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}
else
{
    app.UseHttpsRedirection();
}

app.UseCors();

app.UseAuthorization();

app.MapControllers();

app.Run();
