using CustomerInvoices_Backend.Application.Customers.Interfaces;
using CustomerInvoices_Backend.Application.Customers.Services;
using CustomerInvoices_Backend.Application.Invoices.Interfaces;
using CustomerInvoices_Backend.Application.Invoices.Services;
using Microsoft.Extensions.DependencyInjection;

namespace CustomerInvoices_Backend.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<ICustomersService, CustomersService>();
            services.AddScoped<IInvoicesService, InvoicesService>();

            return services;
        }
    }
}
