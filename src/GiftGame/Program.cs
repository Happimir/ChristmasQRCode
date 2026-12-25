using GiftGame;
using GiftGame.Game;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.Services.AddScoped<IProgressStore, SessionProgressStore>();
await builder.Build().RunAsync();
