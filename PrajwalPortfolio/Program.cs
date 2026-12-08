using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;

namespace PrajwalPortfolio
{
    public class Program
    {
        public static void Main(string[] args)
        {
            CreateHostBuilder(args).Build().Run();
        }

        public static IHostBuilder CreateHostBuilder(string[] args)
        {
            // Keep service registration and routing in Startup while using the modern host.
            return Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(web => web.UseStartup<Startup>());
        }
    }
}
