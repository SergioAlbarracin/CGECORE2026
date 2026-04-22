using Microsoft.AspNetCore.Hosting;

[assembly: HostingStartup(typeof(MicPersonas20.Areas.Identity.IdentityHostingStartup))]
namespace MicPersonas20.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            builder.ConfigureServices((context, services) => {
            });
        }
    }
}