using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using practice_1_BLAZOR;
using practice_1_BLAZOR.ApiRequest;
using practice_1_BLAZOR.ApiRequest.Model.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri("http://localhost:5167") } );
builder.Services.AddScoped<UserService>();
builder.Services.AddScoped<RequestApi>();


await builder.Build().RunAsync();