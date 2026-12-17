using Quartz;

namespace CustomerInvoices_Backend.Api.Infraestructure
{
    public static class ServicesQuartzExtensions
    {
        public static void AddQuartzConfiguration(this IServiceCollection services, IConfiguration configuration, IWebHostEnvironment Env)
        {
            services.AddQuartz();

            // Quartz.Extensions.Hosting hosting
            services.AddQuartzHostedService(options =>
            {
                // when shutting down we want jobs to complete gracefully
                options.WaitForJobsToComplete = true;
            });
        }
    }
}
