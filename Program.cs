using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using BlazorWasm;
using BlazorWasm.Services;


var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddScoped<IStudentsApi ,StudentsApi>();
builder.Services.AddScoped<IGroupApi ,GroupApi>();
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5053/") });
await builder.Build().RunAsync();
