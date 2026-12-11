using CustomerInvoices_Backend.Application.Abstractions.Email;
using CustomerInvoices_Backend.Domain.Repositories;
using CustomerInvoices_Backend.Infrastructure.Email;
using CustomerInvoices_Backend.Infrastructure.Persistence;
using CustomerInvoices_Backend.Infrastructure.Persistence.Mappings;
using CustomerInvoices_Backend.Infrastructure.Persistence.Repositores;
using CustomerInvoices_Backend.Infrastructure.Persistence.Seeders;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace CustomerInvoices_Backend.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddPersistence(configuration);
            services.AddEmail(configuration);

            return services;
        }

        private static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<MongoDbSettings>()
                .Bind(configuration.GetSection(MongoDbSettings.SectionName))
                .Validate(s => !string.IsNullOrWhiteSpace(s.ConnectionString), $"{MongoDbSettings.SectionName}:ConnectionString es obligatorio.")
                .Validate(s => !string.IsNullOrWhiteSpace(s.DatabaseName), $"{MongoDbSettings.SectionName}:DatabaseName es obligatorio.")
                .ValidateOnStart();

            MongoMappings.Register();

            services.AddSingleton<IMongoClient>(sp =>
            {
                var settings = sp.GetRequiredService<IOptions<MongoDbSettings>>().Value;
                return new MongoClient(settings.ConnectionString);
            });

            services.AddSingleton<MongoDbContext>();

            services.AddScoped<ICustomersRepository, CustomersRepository>();
            services.AddScoped<IInvoicesRepository, InvoicesRepository>();
            services.AddScoped<DatabaseSeeder>();

            return services;
        }

        private static IServiceCollection AddEmail(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddOptions<EmailSettings>()
                .Bind(configuration.GetSection(EmailSettings.SectionName))
                .Validate(s => !string.IsNullOrWhiteSpace(s.SmtpHost), $"{EmailSettings.SectionName}:SmtpHost es obligatorio.")
                .Validate(s => s.SmtpPort > 0, $"{EmailSettings.SectionName}:SmtpPort debe ser mayor que 0.")
                .Validate(s => !string.IsNullOrWhiteSpace(s.FromAddress), $"{EmailSettings.SectionName}:FromAddress es obligatorio.")
                .ValidateOnStart();

            services.AddScoped<IEmailService, EmailService>();

            return services;
        }
    }
}
