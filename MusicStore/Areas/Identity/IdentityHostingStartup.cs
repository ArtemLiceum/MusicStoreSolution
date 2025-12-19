using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Identity;
using MusicStore.Data;

[assembly: HostingStartup(typeof(MusicStore.Areas.Identity.IdentityHostingStartup))]
namespace MusicStore.Areas.Identity
{
    public class IdentityHostingStartup : IHostingStartup
    {
        public void Configure(IWebHostBuilder builder)
        {
            // Intentionally left blank to avoid double registration of Identity services.
        }
    }
}
