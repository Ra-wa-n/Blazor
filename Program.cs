using Blazor_Lab3.Models;
using Blazor_Lab3.Services;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

namespace Blazor_Lab3
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");
            builder.Services.AddScoped<IService<Student>,StudentService>();

            builder.Services.AddScoped(sp => new HttpClient {
                BaseAddress = new Uri(
            builder.Configuration["BackEndURL"]
        )
            });

            await builder.Build().RunAsync();
        }
    }
}
