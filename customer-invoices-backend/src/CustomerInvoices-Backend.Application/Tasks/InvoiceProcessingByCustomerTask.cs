using CustomerInvoices_Backend.Application.Invoices.Interfaces;
using Microsoft.Extensions.Logging;
using Quartz;

namespace CustomerInvoices_Backend.Application.Tasks
{
    public class InvoiceProcessingByCustomerTask(IInvoicesService invoicesService, ILogger<InvoiceProcessingByCustomerTask> logger) : IJob
    {
        public const string CustomerIdKey = "customerId";

        public async ValueTask Execute(IJobExecutionContext context, CancellationToken cancellationToken = default)
        {
            var customerId = Guid.Parse(context.MergedJobDataMap.GetString(CustomerIdKey)!);

            logger.LogInformation("Procesando facturas del cliente {CustomerId}.", customerId);

            var processed = await invoicesService.InvoiceProcessingByCustomer(customerId, cancellationToken);

            logger.LogInformation("Cliente {CustomerId}: {Processed} facturas procesadas.", customerId, processed ?? 0);
        }
    }
}
